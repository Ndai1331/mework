namespace Contract.DoctorInfos
{
    public class CreateUpdateDoctorInfoDto
    {
        public Guid DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? Skills { get; set; }
        public string? Profile { set; get; }
        public string? Biography { get; set; }
        public int ODX { get; set; }
        public bool IsVisibled { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? ImageId { get; set; }
    }
}
