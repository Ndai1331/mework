using Application.PushNotificationServices;
using Contract;
using Contract.DocumentFiles;
using Contract.PushNotifications;
using Contract.SigningFiles;
using Contract.SignServices;
using Core.Const;
using Core.Enum;
using Core.Helper;
using Domain.Comments;
using Domain.Identity.Users;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SignClass;
using SqlServ4r.Repository.Comments;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.SigningFiles;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.SignServices
{
    public class SignService : ServiceBase, ISignService, ITransientDependency
    {
        private readonly IConfiguration _configuration;
        private string hostSignService = "";
        private readonly UserManager<User> _userManager;
        private readonly CommentRepository _commentRepository;

        private readonly SigningFileRepository _signingFileRepository;
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly PushNotificationService _pushNotificationService;
        // private readonly IMapper _mapper;
        private string prebuf;
        private string apiId = "";
        private string secret = "";
        public SignService(
            DocumentFileRepository documentFileRepository,
            IWebHostEnvironment environment,
            UserManager<User> userManager,
            IConfiguration configuration,
            CommentRepository commentRepository,
            SigningFileRepository signingFileRepository,
            PushNotificationService pushNotificationService
        // IMapper mapper
        )
        {
            _documentFileRepository = documentFileRepository;
            _userManager = userManager; _commentRepository = commentRepository;

            _environment = environment;
            _configuration = configuration;
            hostSignService = _configuration["SignConfig:Server"];
            _signingFileRepository = signingFileRepository;
            _pushNotificationService = pushNotificationService;
            // _mapper = mapper;
        }


        public async Task<ApiResponseBase<List<DocumentFileDto>>> SignMultifile(List<UserSignRequest> signingFileRequests)
        {
            ApiResponseBase<List<DocumentFileDto>> result = new ApiResponseBase<List<DocumentFileDto>>();
            List<DocumentFileDto> listFileSignSuccess = new List<DocumentFileDto>();
            foreach (var signingFileRequest in signingFileRequests)
            {
                var res = await Sign(signingFileRequest);
                if (!res.IsSuccess)
                {
                    result.StatusCode = res.StatusCode;
                    result.Message = res.Message;
                    return result;
                }
                else
                {
                    listFileSignSuccess.Add(res.Data);
                }
            }
            result.Data = listFileSignSuccess;
            return result;
        }

        public async Task<ApiResponseBase<DocumentFileDto>> Sign(UserSignRequest signingFileRequest)
        {
            DocumentFileDto fileDto = null;
            string fileUrl = string.Empty;

            string DEFAULT_BASE64_IMAGE = string.Empty,
                signImage = string.Empty,
                signUserId = string.Empty;

            byte[] bDataFile, bHinhAnhChuKy;

            ApiResponseBase<DocumentFileDto> result = new ApiResponseBase<DocumentFileDto>();
            try
            {
                var signFileCurrent = await _signingFileRepository.GetAsync(x =>
                    x.FileId == signingFileRequest.FielId && x.Order == signingFileRequest.Order
                );

                int orderPrevious = signingFileRequest.Order - 1;
                var signFilePrevious =
                    signingFileRequest.Order == 1
                        ? null
                        : await _signingFileRepository.GetAsync(x =>
                            x.FileId == signingFileRequest.FielId && x.Order == orderPrevious
                        );

                var item = await _documentFileRepository.GetAsync(x =>
                    x.Id == signingFileRequest.FielId
                );

                var user = await _userManager.FindByIdAsync(signingFileRequest.UserId.ToString());
                signImage = user.SignImgageUrl ?? string.Empty;
                apiId = user.SignKey ?? "fb9b26c024d4410db2d0a5caa53c13d8";
                secret = user.SignSecrect ?? "l6g4arrbkX+twUzitcZvHiOivPcBmcdnufjM0IRh";


                if (string.IsNullOrEmpty(signImage)
                    || string.IsNullOrEmpty(apiId)
                    || string.IsNullOrEmpty(secret))
                {
                    result.Message = "Sign config image, key, secrect not found, please config";
                    result.StatusCode = HttpStatusCode.Conflict;
                    return null;
                }


                if (signFileCurrent != null)
                {
                    signUserId = signingFileRequest.UserId.ToString();
                    fileUrl = signFilePrevious != null ? signFilePrevious.FileUrl : item.PDFURL;
                }
                else
                {
                    result.Message = "Signing file not found";
                    result.StatusCode = HttpStatusCode.Conflict;
                    return null;
                }

                if (string.IsNullOrEmpty(fileUrl))
                {
                    result.Message = "File PDF URL not found";
                    result.StatusCode = HttpStatusCode.Conflict;
                    return null;
                }

                // PDFSigner pDFSigner = new PDFSigner(user.SignKey, user.SignSecrect);

                using (var client = new HttpClient())
                {
                    bHinhAnhChuKy = await client.GetByteArrayAsync(user.SignImgageUrl);
                    bDataFile = await client.GetByteArrayAsync(fileUrl);
                }

                //tạo hàm mới sign by text chữ ký và text ngay_gio_thang_nam
                var signed = await NewSign(pdfFile: bDataFile, byteHinhAnhChuKy: bHinhAnhChuKy,
                    signUserFullName: user.FirstName + " " + user.LastName,
                    order: signingFileRequest.Order, width: 200, height: 100);
                if (signed == null)
                {
                    result.Message = "Có lỗi trong quá trình ký duyệt ! Vui lòng liên hệ CSKH";
                    result.StatusCode = HttpStatusCode.Conflict;
                    return null;
                }
                else
                {
                    // save file ky + url
                    string pathBase = Path.Combine(
                        _environment.WebRootPath,
                        _configuration["Media:DOCUMENT_FILE"]
                    );
                    var fileModel = await FileHelper.UploadFileFromByteArray(
                        signed,
                        user.Id + "_signed.pdf",
                        pathBase,
                        new List<string>() { _configuration["DocumentFile:Extension"] },
                        _configuration["Media:BASE_DOCUMENT_FILE_URL"]
                    );

                    signFileCurrent.FileUrl = fileModel.Url;
                    signFileCurrent.IsReceiverSign = true;
                    signFileCurrent.SignedDate = DateTime.Now;


                    await _signingFileRepository.UpdateAsync(signFileCurrent);
                    //UPDATE FILE URL
                    item.URL = fileModel.Url;
                    await _documentFileRepository.UpdateAsync(item);

                    ////update url file
                    item.URL = fileModel.Url;
                    await _documentFileRepository.UpdateAsync(item);


                    if (!string.IsNullOrEmpty(signingFileRequest.Comment))
                    {

                        await _commentRepository.AddAsync(
                            new Comment()
                            {
                                Content = signingFileRequest.Comment,
                                ContentType = CommentContentType.Note,
                                DestinationId = item.Id,
                                CreatedBy = signingFileRequest.UserId
                            }
                        );
                    }


                    await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                    {
                        PushNotificationType = PushNotificationType.Firebase,
                        EntityId = signFileCurrent.FileId,
                        Entity = EntityEnum.SigningFile.ToString(),
                        Title = NotificationForApp.NotificationTitle["SigningFile"],
                        Content = NotificationForApp.NotificationContent["SigningFileUpdate"] + ": " + user.FirstName + " " + user.LastName,
                        Users = new List<Guid> { signFileCurrent.SenderId }
                    });


                    fileDto = new DocumentFileDto()
                    {
                        Id = item.Id,
                        URL = item.URL,
                        PDFURL = item.PDFURL,
                        FileName = item.FileName,
                    }; //_mapper.Map<DocumentFileDto>(item);
                    result.Data = fileDto;
                }
            }
            catch (Exception ex)
            {
                ex.GetHashCode();
                result.Message = ex.Message;
                result.StatusCode = HttpStatusCode.InternalServerError;
            }
            finally { }

            return result;
        }

        //public static bool VerifySignature(AcroFields fields, String name)
        //{
        //    PdfPKCS7 pkcs7 = fields.VerifySignature(name);
        //    var x = pkcs7.Verify();
        //    return x;
        //}
        // public byte[] Sign(byte[] input, string sHash, int typeSignature, string base64Image, string textOut, string signatureName, int pageSign = 1,
        //     int xPoint = 100, int yPoint = 200, int width = 100, int height = 100)
        // {
        //     //var user = await _userManager.FindByIdAsync(signingFileRequest.UserId.ToString());
        //     //var signClient = new SignClient(apiId, secret, "sign", "Vn");
        //     string base64pdf = Convert.ToBase64String(input);

        //     var pdfOriginalData = new
        //     {
        //         base64image = base64Image,
        //         hashalg = sHash,
        //         textout = textOut,
        //         pagesign = pageSign,
        //         signaturename = signatureName,
        //         xpoint = xPoint,
        //         ypoint = yPoint,
        //         width = width,
        //         height = height,
        //         typesignature = typeSignature,
        //         base64pdf = base64pdf
        //     };
        //     string pdfStringJson = JsonConvert.SerializeObject(pdfOriginalData);
        //     //var responseString = signClient.UploadString("/api/v2/pdf/sign/originaldata", "POST", pdfStringJson);
        //     //var dataSigned = JsonConvert.DeserializeObject<ApiResp>(responseString);
        //     //if (dataSigned.status == 0)
        //     //{
        //     //    var bytesout = Convert.FromBase64String(dataSigned.obj.ToString());
        //     //    return bytesout;
        //     //}

        //     return null;
        // }



        public async Task<byte[]?> NewSign(byte[] pdfFile,
         byte[] byteHinhAnhChuKy, int order,
        string signUserFullName,
            int width = 150, int height = 80)
        {
            //SignClass.SignText signClass = new SignClass.SignText(apiId, secret, $"{_configuration["SignConfig:Server"] ?? "https://sign-hn10.vin-hsm.com"}");
            //order += 1;
            //string orderStr = order > 9 ? order.ToString() : $"0{order}";
            //var dataSigned = signClass.SignTextLocationCustomize(new SignPdfInput()
            //{
            //    datapdf = pdfFile,
            //    //condau = File.ReadAllBytes("image/condau.png"),
            //    chukytuoi = byteHinhAnhChuKy,
            //    signaturename = Guid.NewGuid().ToString(),
            //    // chucvu = "PGS TS BS",
            //    nguoiky = signUserFullName,
            //    fontsize = 9,
            //    fontcolor = "#002f7a",
            //    padtop = 0,
            //    width = width,
            //    height = height,
            //    pagesign = -1,
            //    typesignature = 3,
            //    hashalg = "SHA-256",
            //    textsign = $"<<DIGITASIGNATURE{orderStr}>>"
            //}, xOffset: 80, yOffset: 20); // x : lùi về trái  , y : di chuyển lên trên

            SignTextV2 signClass = new SignTextV2(apiId, secret, $"{_configuration["SignConfig:Server"] ?? "http://hsm.3asoft.vn"}");
            var base64SignImg = byteHinhAnhChuKy != null ? Convert.ToBase64String(byteHinhAnhChuKy) : null;
            order += 1;
            string orderStr = order > 9 ? order.ToString() : $"0{order}";
            var hit = PdfPigSignLocator.Find(pdfFile, orderStr);
            var dataSigned = await signClass.Signature(new PdfSignRequest()
            {
                base64pdf = Convert.ToBase64String(pdfFile),
                hashalg = "SHA256",
                typesignature = base64SignImg != null ? 3 : 1,
                textout = signUserFullName,
                base64image = base64SignImg,
                base64SignImage = base64SignImg,

                signaturename = $"<<DIGITASIGNATURE{orderStr}>>",

                xpoint = (int)(hit?.X - 5 ?? 0),
                ypoint = (int)(hit?.Y - 30 ?? 0),
                pagesign = hit?.Page ?? 0,

                TextLocationIdentifier = hit != null ? $"<<DIGITASIGNATURE{orderStr}>>" : null,

                width = width,
                height = height,
                AppendDateSign = true,
                DateFormatString = "dd/MM/yyyy HH:mm:ss",
                FontSize = 9f
            });
            return dataSigned;
        }
    }
}
