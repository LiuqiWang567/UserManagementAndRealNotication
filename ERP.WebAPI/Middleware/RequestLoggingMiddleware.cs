namespace ERP.WebAPI.Middleware
{
//    这是一个 ASP.NET Core WebAPI 全局请求日志中间件：
//客户端每调用一个接口，都会被它拦截；
//记录请求方式、接口地址、响应状态码、执行耗时；
//无论接口正常 / 报错，都会打印日志，方便排查接口性能、请求异常；
//提供扩展方法，一行代码即可全局启用。
    public class RequestLoggingMiddleware
    {
        //核心作用：自动记录每一个接口请求的 请求方式、请求地址、响应状态码、接口耗时。
        private readonly RequestDelegate _next;//调用管道里下一个环节。
        private readonly ILogger<RequestLoggingMiddleware> _logger;//框架自带日志工具，用来打印日志、输出内容到控制台 / 日志文件。

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        //核心方法 InvokeAsync（请求入口）,中间件固定入口方法，每来一个 HTTP 请求，框架都会自动执行这个方法。
        public async Task InvokeAsync(HttpContext context)
        {
            //记录请求进入当前中间件的时间，用来最后计算接口耗时。
            var startTime = DateTime.Now;
            try
            {
                //放行请求：把请求交给管道里下一个中间件 / 真正的接口控制器去执行业务逻辑。
                await _next(context);
            }
            finally
            {
                //当前时间 - 开始时间 = 接口总耗时
                var duration = DateTime.Now - startTime;
                //_logger.LogInformation：输出普通信息日志
                _logger.LogInformation(
                    "Request {Method} {Path} responded {StatusCode} in {Duration}ms",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    duration.TotalMilliseconds);
            }
        }
    }

    // 扩展方法，方便在 Program.cs 一行启用这个中间件,静态扩展类，给 IApplicationBuilder（应用程序管道）增加一个新方法：UseRequestLogging()
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            //builder.UseMiddleware<>：框架原生方法，启用指定中间件,不用写复杂代码，在 Program.cs 里只需要一行就能开启日志中间件：app.UseRequestLogging();
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }


}
