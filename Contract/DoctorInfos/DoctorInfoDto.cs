using Contract.Services;
using Contract.Specialties;

namespace Contract.DoctorInfos
{
	public class DoctorInfoDto
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? Skills { get; set; }
        public string? Profile { set; get; }
        public string? Biography { get; set; }
        public int ODX { get; set; } = 0;
        public bool IsVisibled { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? ImageId { get; set; }
        public string? Slug { get; set; }
        public List<BasicSpecialtyDto> BasicSpecialties { set; get; } = new List<BasicSpecialtyDto>();
        public List<BasicServiceDto> BasicServices { set; get; } = new List<BasicServiceDto>();

	}
}
