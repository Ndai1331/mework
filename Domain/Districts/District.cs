using Domain.Identity.Users;
using Domain.Provinces;
using Domain.Wards;

namespace Domain.Districts
{
    public class District
    {
        public District() 
        { 
            ODX = 0;
        }

        public Guid Id { get; set;}
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public  Guid? CreatedBy { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public Guid? ProvinceId { get; set; }
        public Province? Province { get; set; }
        public User? User { get; set; }
        public List<Ward> Wards { get; set; }
    }
    
}