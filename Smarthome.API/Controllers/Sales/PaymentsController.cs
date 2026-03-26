using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Smarthome.Application.Helpers;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;

namespace Smarthome.API.Controllers.Sales
{
    [Route("api/payments")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public PaymentsController(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        // GET /api/payments/vnpay-return
        [HttpGet("vnpay-return")]
        public async Task<IActionResult> VNPayReturn([FromQuery] Dictionary<string, string> vnpData)
        {
            var hashSecret = _config["VNPay:HashSecret"]!;
            var frontendUrl = "http://localhost:4200";

            if (!VNPayHelper.VerifySignature(vnpData, hashSecret))
                return Redirect($"{frontendUrl}/orders?payment=failed");

            var orderId = int.Parse(vnpData.GetValueOrDefault("vnp_TxnRef", "0"));
            var responseCode = vnpData.GetValueOrDefault("vnp_ResponseCode", "");

            var order = await _unitOfWork.Repository<Order>().GetByIdAsync(orderId);
            if (order == null)
                return Redirect($"{frontendUrl}/orders?payment=failed");

            if (responseCode == "00")
            {
                order.Status = OrderStatus.Confirmed;
                _unitOfWork.Repository<Order>().Update(order);
                await _unitOfWork.CompleteAsync();
                return Redirect($"{frontendUrl}/orders/{orderId}?payment=success");
            }

            return Redirect($"{frontendUrl}/orders/{orderId}?payment=failed");
        }
    }
}
