using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERP.WebAPI.Filters
{
    //这是 ASP.NET Core 全局异常过滤器，作用：统一捕获整个接口项目里所有未处理的报错，
    //    记录错误日志，
    //    并返回统一格式的错误响应给前端，不用每个接口单独写 try-catch。
    public class GlobalExceptionFilter : IExceptionFilter
    {//IExceptionFilter：框架规定的异常过滤器接口，实现这个接口，才能让框架自动捕获接口异常。
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }
        //过滤器固定方法：接口一旦抛出异常，框架会自动执行这个方法。
        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "An unhandled exception occurred");

            context.Result = new ObjectResult(new
            {
                Code = 500,
                Message = "服务器内部错误",
                Details = context.Exception.Message
            })
            {
                StatusCode = 500
            };
//            告诉框架这个异常我已经处理完了。
//如果不写这行，框架会继续往外抛异常，前端会收到原生报错页，不会走上面自定义的返回格式。
            context.ExceptionHandled = true;
        }
    }
}
