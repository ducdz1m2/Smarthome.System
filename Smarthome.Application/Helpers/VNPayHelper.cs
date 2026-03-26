using System.Security.Cryptography;
using System.Text;

namespace Smarthome.Application.Helpers
{
    public static class VNPayHelper
    {
        public static string HmacSHA512(string key, string data)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var dataBytes = Encoding.UTF8.GetBytes(data);
            using var hmac = new HMACSHA512(keyBytes);
            var hash = hmac.ComputeHash(dataBytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        public static string BuildPaymentUrl(
            string tmnCode, string hashSecret, string baseUrl,
            string returnUrl, int orderId, long amount,
            string orderInfo, string ipAddress)
        {
            var vnpParams = new SortedDictionary<string, string>
            {
                ["vnp_Version"] = "2.1.0",
                ["vnp_Command"] = "pay",
                ["vnp_TmnCode"] = tmnCode,
                ["vnp_Amount"] = (amount * 100).ToString(),
                ["vnp_CurrCode"] = "VND",
                ["vnp_TxnRef"] = orderId.ToString(),
                ["vnp_OrderInfo"] = orderInfo,
                ["vnp_OrderType"] = "other",
                ["vnp_Locale"] = "vn",
                ["vnp_ReturnUrl"] = returnUrl,
                ["vnp_IpAddr"] = ipAddress,
                ["vnp_CreateDate"] = DateTime.Now.ToString("yyyyMMddHHmmss"),
            };

            var query = string.Join("&", vnpParams.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
            var secureHash = HmacSHA512(hashSecret, query);
            return $"{baseUrl}?{query}&vnp_SecureHash={secureHash}";
        }

        public static bool VerifySignature(IDictionary<string, string> vnpData, string hashSecret)
        {
            vnpData.TryGetValue("vnp_SecureHash", out var secureHash);
            secureHash ??= "";
            var filtered = new SortedDictionary<string, string>(
                vnpData.Where(kv => kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                       .ToDictionary(kv => kv.Key, kv => kv.Value));
            var query = string.Join("&", filtered.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
            var computed = HmacSHA512(hashSecret, query);
            return computed.Equals(secureHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
