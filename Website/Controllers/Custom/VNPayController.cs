using Contract;
using Contract.Appointments;
using Contract.VNPays;
using Domain.VNPays;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Globalization;
using System.Text;
using Website.Models;
using Website.Services.Auth;
using Website.Utils;

namespace Website.Controllers.Custom
{
    public class VNPayController : Controller
    {
        private readonly ILogger<VNPayController> _logger;
        private readonly IAuthService _authService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly VnPayLibrary _vnPayLibrary = new VnPayLibrary();
        private readonly IOptions<RemoteAPIConfig> _remoteOptions;
        private readonly IOptions<VNPaySettings> _vnpSettings;

        public VNPayController(ILogger<VNPayController> logger,
            IAuthService authService,
            IHttpClientFactory httpClientFactory,
            VnPayLibrary vnPayLibrary,
            IOptions<RemoteAPIConfig> remoteOptions,
            IOptions<VNPaySettings> vnpSettings)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _vnPayLibrary = vnPayLibrary ?? throw new ArgumentNullException(nameof(vnPayLibrary));
            _remoteOptions = remoteOptions ?? throw new ArgumentNullException(nameof(remoteOptions));
            _vnpSettings = vnpSettings ?? throw new ArgumentNullException(nameof(vnpSettings));
        }

        /*
         * URL Return: Dùng để hiển thị màn hình thông báo kết quả giao dịch tới khách hàng (Xử lý ở Frontend)
         * URL IPN: Dùng để cập nhật kết quả thanh toán của giao dịch từ VNPAY gửi về máy chủ của Website TMĐT. Sử dụng URL IPN là để tránh việc kết nối Internet của khách hàng không ổn định, tăng tỷ lệ thành công của giao dịch.
         */
        public async Task<IActionResult> PaymentProcessing(string? appointmentId = null)
        {
            try
            {
                if (string.IsNullOrEmpty(appointmentId))
                {
                    return Json(new { message = "Đơn hàng không tồn tại" });
                }

                var auth = await _authService.AuthAsync(new Contract.Identity.UserManager.UserModel());
                var client = _httpClientFactory.CreateClient("Website");
                if (auth != null && auth.ContainsKey("AccessToken"))
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + auth["AccessToken"]);

                var request = new HttpRequestMessage(HttpMethod.Get, $"{_remoteOptions.Value.AppointmentUrl}/{appointmentId}");
                var result = await client.SendAsync(request);
                var response = await result.Content.ReadAsStringAsync();
                var dataResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<AppointmentDto>>(response) : null;

                if (dataResult == null || dataResult.Data == null)
                {
                    return Json(new { message = "Đơn hàng không tồn tại" });
                }

                var appointment = dataResult.Data;

                if (string.IsNullOrEmpty(_vnpSettings.Value.VnpTmnCode) || string.IsNullOrEmpty(_vnpSettings.Value.VnpHashSecret))
                {
                    var message = "Vui lòng cấu hình các tham số: vnp_TmnCode,vnp_HashSecret";
                    WriteVnpLog(new VNPayLog
                    {
                        Name = _vnPayLibrary.PAYMENT_PROCESSING,
                        Message = message,
                        PatientId = appointment.PatientId
                    });
                    return Json(new { IsSuccess = true, message });
                }

                var total = Convert.ToInt64(appointment.TotalAmount);
                string infor = $"Thanh toan don hang dich vu, ma don hang: {appointment.TransactionId}";

                string returnUrl = _vnpSettings.Value.ReturnUrl;
                if (string.IsNullOrEmpty(returnUrl))
                    returnUrl = $"{Request.Scheme}://{Request.Host.Host}:{Request.Host.Port ?? 80}/vnpay/paymentresult";

                //Build URL for VNPAY
                _vnPayLibrary.AddRequestData("vnp_Version", _vnPayLibrary.VERSION);
                _vnPayLibrary.AddRequestData("vnp_Command", "pay");
                _vnPayLibrary.AddRequestData("vnp_TmnCode", _vnpSettings.Value.VnpTmnCode);
                _vnPayLibrary.AddRequestData("vnp_Amount", (total * 100).ToString(CultureInfo.InvariantCulture)); //Số tiền thanh toán. Số tiền không mang các ký tự phân tách thập phân, phần nghìn, ký tự tiền tệ. Để gửi số tiền thanh toán là 100,000 VND (một trăm nghìn VNĐ) thì merchant cần nhân thêm 100 lần (khử phần thập phân), sau đó gửi sang VNPAY là: 10000000        
                _vnPayLibrary.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
                _vnPayLibrary.AddRequestData("vnp_CurrCode", "VND");
                _vnPayLibrary.AddRequestData("vnp_IpAddr", Utils.Utils.GetIpAddress());

                var locale = string.Empty;
                _vnPayLibrary.AddRequestData("vnp_Locale", !string.IsNullOrEmpty(locale) ? locale : "vn");
                _vnPayLibrary.AddRequestData("vnp_OrderInfo", infor);
                _vnPayLibrary.AddRequestData("vnp_OrderType", "other"); //default value: other
                _vnPayLibrary.AddRequestData("vnp_ReturnUrl", returnUrl);

                //orderid = ""
                _vnPayLibrary.AddRequestData("vnp_TxnRef", appointment.TransactionId ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()); // Mã tham chiếu của giao dịch tại hệ thống của merchant. Mã này là duy nhất dùng để phân biệt các đơn hàng gửi sang VNPAY. Không được trùng lặp trong ngày

                //Add Params of 2.1.0 Version
                _vnPayLibrary.AddRequestData("vnp_ExpireDate", string.Empty);

                //Billing
                _vnPayLibrary.AddRequestData("vnp_Bill_Mobile", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Bill_Email", string.Empty);
                var fullName = appointment.PatientName ?? appointment.PatientInfo?.FullName;
                if (!string.IsNullOrEmpty(fullName))
                {
                    var indexof = fullName.IndexOf(' ');
                    _vnPayLibrary.AddRequestData("vnp_Bill_FirstName", fullName.Substring(0, indexof));
                    _vnPayLibrary.AddRequestData("vnp_Bill_LastName", fullName.Substring(indexof + 1, fullName.Length - indexof - 1));
                }
                _vnPayLibrary.AddRequestData("vnp_Bill_Address", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Bill_City", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Bill_Country", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Bill_State", "");

                // Invoice
                _vnPayLibrary.AddRequestData("vnp_Inv_Phone", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Inv_Email", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Inv_Customer", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Inv_Address", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Inv_Company", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Inv_Taxcode", string.Empty);
                _vnPayLibrary.AddRequestData("vnp_Inv_Type", string.Empty);

                var paymentUrl = _vnPayLibrary.CreateRequestUrl(_vnpSettings.Value.VnpUrl, _vnpSettings.Value.VnpHashSecret);

                return Json(new { url = paymentUrl });
            }
            catch
            {
                return Json(new { IsSuccess = true, message = "Đã có lỗi xảy ra trong quá trình thanh toán!" });
            }
        }

        /// <summary>
        /// Sau khi thanh toán thành công trả về kết quả và hiển thị trên màn hình thanh toán thành công của tmdt
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> PaymentResult()
        {
            if (Request.Query.Count <= 0)
            {
                return RedirectToAction("ErrorWithMsg", "Error");
            }

            var vnpayData = Request.Query;

            foreach (var s in vnpayData.ToArray())
            {
                //get all querystring data
                if (s.Key.StartsWith("vnp_"))
                {
                    _vnPayLibrary.AddResponseData(s.Key, s.Value);
                }
            }

            //vnp_TxnRef: Ma don hang merchant gui VNPAY tai command=pay    
            //vnp_TransactionNo: Ma GD tai he thong VNPAY
            //vnp_ResponseCode:Response code from VNPAY: 00: Thanh cong, Khac 00: Xem tai lieu
            //vnp_SecureHash: HmacSHA512 cua du lieu tra ve

            var transactionId = _vnPayLibrary.GetResponseData("vnp_TxnRef");
            var vnpayTranId = _vnPayLibrary.GetResponseData("vnp_TransactionNo");
            var vnpResponseCode = _vnPayLibrary.GetResponseData("vnp_ResponseCode");
            var vnpTransactionStatus = _vnPayLibrary.GetResponseData("vnp_TransactionStatus");
            var vnpSecureHash = _vnPayLibrary.GetResponseData("vnp_SecureHash");
            var vnpResponseMess = _vnPayLibrary.GetResponseMessage(vnpResponseCode);
            var terminalId = _vnPayLibrary.GetResponseData("vnp_TmnCode");
            var bankCode = _vnPayLibrary.GetResponseData("vnp_BankCode");
            var bankTranNo = _vnPayLibrary.GetResponseData("vnp_BankTranNo");
            var orderInfo = _vnPayLibrary.GetResponseData("vnp_OrderInfo");
            var vnpAmount = Convert.ToInt64(_vnPayLibrary.GetResponseData("vnp_Amount")) / 100;

            var checkSignature = _vnPayLibrary.ValidateSignature(vnpSecureHash, _vnpSettings.Value.VnpHashSecret);
            if (checkSignature)
            {
                bool isPayment = vnpResponseCode == "00" && vnpTransactionStatus == "00";
                string appointmentId = string.Empty;

                var input = new UpdateAppointmentDto()
                {
                    PaymentStatus = Core.Enum.PaymentStatusType.Unpaid,
                    Status = Core.Enum.BookingAppointmentStatusType.Booking,
                    MedicalCheckUpCode = vnpayTranId,
                    Note = vnpResponseMess
                };

                if (isPayment)
                {
                    input = new UpdateAppointmentDto()
                    {
                        PaymentStatus = Core.Enum.PaymentStatusType.Paid,
                        Status = Core.Enum.BookingAppointmentStatusType.Confirmed,
                        MedicalCheckUpCode = vnpayTranId
                    };
                }

                var auth = await _authService.AuthAsync(new Contract.Identity.UserManager.UserModel());

                var client = _httpClientFactory.CreateClient("Website");

                if (auth != null && auth.ContainsKey("AccessToken"))
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + auth["AccessToken"]);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, string.Format(_remoteOptions.Value.AppointmentUpdateByTransactionUrl, transactionId));
                request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");

                var result = await client.SendAsync(request);
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    var dataResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<AppointmentDto>>(response) : null;

                    appointmentId = dataResult?.Data.Id.ToString() ?? string.Empty;
                    TempData["AppointmentPayment"] = new Dictionary<string, string>()
                    {
                        { "VNPayTransactionId", vnpayTranId },
                        { "Message", isPayment ? "" : vnpResponseMess }
                    };
                }

                #region VNPay log
                string? userId = auth?["UserId"].ToString();

                VNPayLogDto vNPayLog = new VNPayLogDto()
                {
                    Id = Guid.NewGuid(),
                    Name = orderInfo,
                    Message = vnpResponseMess,
                    VnpAmount = vnpAmount.ToString(),
                    VnpTranNo = bankTranNo,
                    VnpTranCode = vnpayTranId,
                    PatientId = !string.IsNullOrEmpty(userId) ? Guid.Parse(userId) : null,
                    VnpBankCode = bankCode,
                    VnpTmnCode = terminalId,
                    VnpTxnRef = transactionId
                };

                request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.Value.VNPayLog);
                request.Content = new StringContent(JsonConvert.SerializeObject(vNPayLog), Encoding.UTF8, "application/json");
                
                await client.SendAsync(request);
                #endregion

                return RedirectToAction("PaymentStatus", "Service", new { id = appointmentId });
            }

            return RedirectToAction("ErrorWithMsg", "Error");
        }

        #region Private method
        private void WriteVnpLog(VNPayLog log)
        {
            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.Value.VNPayLog);
            request.Content = new StringContent(JsonConvert.SerializeObject(log), Encoding.UTF8, "application/json");

            _ = client.SendAsync(request);
        }
        #endregion
    }
}
