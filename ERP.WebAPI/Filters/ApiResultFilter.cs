using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERP.WebAPI.Filters
{
    //这是统一返回格式过滤器，把接口所有正常返回的数据，自动包装成固定 JSON 结构，前端不用适配多种返回样式。
    public class ApiResultFilter : IResultFilter
    {
        //        IResultFilter：结果过滤器接口
        //接口执行完业务逻辑、准备返回数据给前端时，框架会自动触发它。

//        OnResultExecuting：接口返回数据之前执行
//这里方法体为空，代表什么都不做，只是实现接口必填方法。
        public void OnResultExecuting(ResultExecutingContext context) { }

//        OnResultExecuted：接口业务逻辑跑完、正要把数据发给前端时执行
//context：包含本次接口要返回的结果、响应状态码等信息
        public void OnResultExecuted(ResultExecutedContext context)
        {
//            context.Result：接口原本要返回的内容
//is ObjectResult：判断是不是普通对象 / JSON 返回（绝大多数业务接口都是这种）
//objectResult.Value != null：排除返回空数据的情况

            if (context.Result is ObjectResult objectResult && objectResult.Value != null)
            {
                objectResult.Value = new
                {
                    Code = context.HttpContext.Response.StatusCode,
                    Message = "Success",
                    Data = objectResult.Value
                };
            }
        }
    }
}