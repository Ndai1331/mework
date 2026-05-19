using System.Text;
using Core.Enum;
using Domain.QLDH_Entities;

namespace Contract.Identity.UserManager
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public int Count { get; set; } = 0;
        public string UserName { get; set; }
        public string UserCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public Gender Gender { get; set; }
        public DateTime DOB { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public string AvatarURL { get; set; }
        public string? SignImgageUrl { get; set; }

        public string? SignKey { get; set; }
        public string? SignSecrect { get; set; }
        public Guid? BloodTypeId { set; get; }
        public string? CitizenIDNumber { get; set; }
        public Guid? CountryId { get; set; }
        public string? CountryName { get; set; }
        public Guid? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
        public Guid? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public Guid? WardId { get; set; }
        public string? WardName { get; set; }
        public string? Address { get; set; }
        public Guid? DependsId { get; set; }
        public int? Relationship { get; set; }

        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public int? ODX { get; set; }

        //declare examination results
        public string? DOBString { get; set; }

        public List<XML_RESULT_EXAMINATION>? xML_RESULT_EXAMINATIONs { get; set; }
        public string UserExaminationShortSumary
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Mã lượt khám:</b> {xML_RESULT.MA_LK} <br/>"
                                + $"<b>Phân loại sức khỏe:</b> {xML_RESULT.PHAN_LOAI_SK} <br/> <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }

        public string UserExaminationBenhTat
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"{xML_RESULT.BENH_TAT} <br/> <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }

        public string UserExaminationBMI
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        decimal? chieuCao =
                                (
                                    xML_RESULT.CHIEU_CAO.HasValue
                                        ? (xML_RESULT.CHIEU_CAO.Value * (decimal)0.01)
                                        : null
                                ),
                            cangNang = xML_RESULT.CAN_NANG.HasValue ? xML_RESULT.CAN_NANG : null,
                            bmi = 0;
                        if (chieuCao != null && cangNang != null)
                            bmi = Math.Round(cangNang.Value / (chieuCao.Value * chieuCao.Value), 2);

                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Chiều cao:</b> {(chieuCao.HasValue ? chieuCao + " m" : "Không có thông tin")} <br/>"
                                + $"<b>Câng nặng:</b> {(cangNang.HasValue ? cangNang.Value + " kg" : "Không có thông tin")} <br/>"
                                + $"<b>BMI:</b> {bmi.Value} <br/>  <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }

        public string UserExaminationChiSo
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        decimal? huyetApTamThu = xML_RESULT.HUYET_AP_TAM_THU.HasValue
                                ? xML_RESULT.HUYET_AP_TAM_THU.Value
                                : null,
                            huyetApTamTruong = xML_RESULT.HUYET_AP_TAM_TRUONG.HasValue
                                ? xML_RESULT.HUYET_AP_TAM_TRUONG
                                : null,
                            huyetAp = null;
                        if (huyetApTamThu != null && huyetApTamTruong != null)
                            huyetAp = Math.Round(huyetApTamThu.Value / huyetApTamTruong.Value, 2);

                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Mạch:</b> {(xML_RESULT.MACH.HasValue ? xML_RESULT.MACH.Value : "Không có thông tin")} <br/>"
                                + $"<b>Huyết áp:</b> {(huyetAp.HasValue ? huyetAp.Value : "Không có thông tin")} <br/>"
                                + $"<b>Nhiệt độ:</b> {(xML_RESULT.NHIET_DO.HasValue ? xML_RESULT.NHIET_DO.Value : "Không có thông tin")} <br/>"
                                + $"<b>Nhịp thở:</b> {(xML_RESULT.NHIP_THO.HasValue ? xML_RESULT.NHIP_THO.Value : "Không có thông tin")} <br/>  <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }

        public string UserExaminationCDHA_TDCN
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Thông tin:</b> {xML_RESULT.CDHA_TDCN} <br/>  <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }

        public string UserExaminationXNNT
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Thông tin:</b> {xML_RESULT.XN_NUOC_TIEU} <br/>  <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }

        public string UserExaminationXNMAU
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Thông tin:</b> {xML_RESULT.XN_MAU} <br/>  <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }
        public string UserExaminationXNKHAC
        {
            get
            {
                StringBuilder rs = new StringBuilder();
                if (xML_RESULT_EXAMINATIONs != null && xML_RESULT_EXAMINATIONs.Count() > 0)
                {
                    foreach (var xML_RESULT in xML_RESULT_EXAMINATIONs)
                    {
                        rs.Append(
                            $" <b>Ngày khám:</b> {xML_RESULT.NGAY_KHAM} <br/> "
                                + $"<b>Thông tin:</b> {xML_RESULT.XN_KHAC} <br/>  <hr>"
                        );
                    }
                }
                return rs.ToString();
            }
        }
    }
}
