using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ECommerce.Filters;

/// <summary>
/// 一个 Action Filter，用于记录方法调用的入参和出参。
/// 通过依赖注入获取 ILogger 实例。
/// </summary>
public class LogActionParametersAttribute : IAsyncActionFilter
{
    private readonly ILogger<LogActionParametersAttribute> _logger;

    public LogActionParametersAttribute(ILogger<LogActionParametersAttribute> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var actionName = context.ActionDescriptor.DisplayName;

        // 使用 System.Text.Json 安全地序列化参数
        var parameters = JsonSerializer.Serialize(context.ActionArguments);
        _logger.LogInformation("--> Action '{ActionName}' executing with arguments: {Parameters}", actionName, parameters);
        
        // 执行 Action
        var executedContext = await next();
        
        // Action 执行后
        if (executedContext.Exception is not null)
        {
            // 异常不记录返回值，异常信息由其他中间件或 Serilog 本身记录
        }
        else if (executedContext.Result is not null)
        {
            // 检查 Result 是否为 ObjectResult (如 OkObjectResult, BadRequestObjectResult 等)
            // 如果是，我们只关心它的 Value 属性
            object resultToLog = executedContext.Result;
            if (executedContext.Result is ObjectResult objectResult)
            {
                resultToLog = objectResult.Value ?? "null";
            }
            _logger.LogInformation("<-- Action '{ActionName}' executed with result: {Result}", actionName, JsonSerializer.Serialize(resultToLog));
        }
    }
}