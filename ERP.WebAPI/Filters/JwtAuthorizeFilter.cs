using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace ERP.WebAPI.Filters
{
//    这是JWT 身份认证过滤器，用来拦截接口请求、校验登录令牌（Token）：
//没带 Token、Token 格式不对、篡改 / 过期，直接拒绝访问；校验通过才允许调用接口，实现接口登录鉴权。
    public class JwtAuthorizeFilter : IAuthorizationFilter
    {
        //IAuthorizationFilter：框架授权过滤器接口，请求进入接口前，框架会自动执行它做权限校验
        private readonly IConfiguration _config;
        //IConfiguration：读取 appsettings.json 配置文件的工具
        public JwtAuthorizeFilter(IConfiguration config)
        {
            _config = config;
        }
        //请求到达接口之前，框架自动执行这个方法，做身份校验；context 包含当前请求、响应等所有信息。
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //从请求头 Authorization 取值，前端登录后要把 Token 放在这里
            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            //规则规范：合法 Token 前缀必须是 Bearer （固定格式）
            if (authHeader == null || !authHeader.StartsWith("Bearer "))
            {
//                判断逻辑：
//没拿到值 或者 前缀不对 → 直接返回 401 未授权，提示「未授权访问」
//return：终止后续代码，请求不会进到接口里
                context.Result = new UnauthorizedObjectResult(new { Message = "未授权访问" });
                return;
            }
            //去掉前面的 Bearer 前缀，只保留真正的令牌内容。读取密钥、初始化工具
            var token = authHeader.Substring("Bearer ".Length);
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            //JwtSecurityTokenHandler：官方 JWT 解析 / 校验工具类
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
//                TokenValidationParameters 是校验规则配置，逐条解释：
//ValidateIssuerSigningKey = true：开启密钥校验，防止 Token 被篡改
//IssuerSigningKey：指定使用的加密密钥（和签发 Token 的密钥必须一致）
//ValidateIssuer = true + ValidIssuer：校验签发方，只认可配置里指定的平台签发的 Token
//ValidateAudience = true + ValidAudience：校验接收方，限制 Token 只能给当前项目使用
//ValidateLifetime = true：开启有效期校验，过期 Token 直接判定无效
//ClockSkew = TimeSpan.Zero：不允许时间偏移，到点就立即判定过期
//ValidateToken 执行校验：全部规则通过，就正常放行，请求进入接口。
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _config["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _config["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out _);
            }
            catch
            {
//                只要上面任意一条校验不通过（篡改、过期、签发方不对等），都会触发异常：
//统一返回 401 状态码，提示「Token 无效或已过期」，拒绝访问接口。
                context.Result = new UnauthorizedObjectResult(new { Message = "Token无效或已过期" });
            }
        }
    }
}
