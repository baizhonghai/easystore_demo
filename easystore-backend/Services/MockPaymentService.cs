using ECommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    /// <summary>
    /// 模拟支付服务。在真实场景中，这里会与第三方支付网关（如Stripe, PayPal, Alipay）交互。
    /// </summary>
    public class MockPaymentService : IPaymentService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MockPaymentService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Task<string> CreatePaymentUrlAsync(Order order)
        {
            // 在真实应用中，你会用订单ID、总金额等信息调用支付网关API，获取一个真实的支付URL。
            // 这里我们模拟一个URL，它会指向我们的支付回调接口，并带上成功或失败的参数。

            var request = _httpContextAccessor.HttpContext!.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";

            // 模拟一个支付页面，用户点击后会触发支付回调
            var mockPaymentUrl = $"{baseUrl}/mock-payment.html?orderId={order.Id}&totalPrice={order.TotalPrice}&successUrl={baseUrl}/api/orders/payment-notify";

            return Task.FromResult(mockPaymentUrl);
        }
    }
}