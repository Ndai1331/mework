using Core.Enum;
using System.Text.Json.Serialization;

namespace Contract.DoctorInfos
{
    public class DoctorInfoFilterPagingDto : BaseFilterPagingDto
    {
        public Guid? DoctorInfoId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? SpecialtyId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public WebDoctorFilterEnum? FilterEnum { get; set; } = WebDoctorFilterEnum.Doctor;
    }
}
