using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace KHOTEL.Services
{
    public class MomoService
    {
        private readonly string _endpoint = "https://test-payment.momo.vn/v2/gateway/api/create";
        private readonly string _partnerCode = "MOMO";
        private readonly string _accessKey = "F8BBA842ECF85";
        private readonly string _secretKey = "K951B6PE1waDMi640xX08PD3vg6EkVlz";
        private readonly string _redirectUrl = "https://localhost:7120/DatPhong/ReturnMoMo";
        private readonly string _ipnUrl = "https://localhost:7120/DatPhong/NotifyMoMo";


        public async Task<string> CreatePaymentRequest(decimal amount, string orderId, string orderInfo)
        {
            var requestId = Guid.NewGuid().ToString();
            var rawHash =
                $"accessKey={_accessKey}&amount={amount}&extraData=&ipnUrl={_ipnUrl}&orderId={orderId}" +
                $"&orderInfo={orderInfo}&partnerCode={_partnerCode}&redirectUrl={_redirectUrl}&requestId={requestId}&requestType=captureWallet";

            var signature = SignSHA256(rawHash, _secretKey);

            var data = new
            {
                partnerCode = _partnerCode,
                accessKey = _accessKey,
                requestId = requestId,
                amount = amount.ToString(),
                orderId = orderId,
                orderInfo = orderInfo,
                redirectUrl = _redirectUrl,
                ipnUrl = _ipnUrl,
                extraData = "",
                requestType = "captureWallet",
                signature = signature,
                lang = "vi"
            };

            using var client = new HttpClient();
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_endpoint, content);
            var result = await response.Content.ReadAsStringAsync();

            var json = JsonDocument.Parse(result);
            return json.RootElement.GetProperty("payUrl").GetString();
        }

        private string SignSHA256(string text, string key)
        {
            var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
            byte[] hashValue = hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
            return BitConverter.ToString(hashValue).Replace("-", "").ToLower();
        }
    }
}
