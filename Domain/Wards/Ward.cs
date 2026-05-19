using Domain.Identity.Users;
using Domain.Districts;

namespace Domain.Wards
{
    public class Ward
    {
        public Ward() 
        { 
            ODX = 0;
        }

        public Guid Id { get; set;}
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public  Guid? CreatedBy { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public Guid? DistrictId { get; set; }
        public District? District { get; set; }
        public List<User> Users { get; set; }
    }

}