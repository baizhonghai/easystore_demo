using ECommerce.Models;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentUrlAsync(Order order);
    }
}