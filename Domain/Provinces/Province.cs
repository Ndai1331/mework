using Domain.Districts;
using Domain.Identity.Users;

namespace Domain.Provinces
{
    public class Province
    {
        public Province() 
        { 
            ODX = 0;
        }

        public Guid Id { get; set;}
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public  Guid? CreatedBy { get; set; }
        public string? CountryCode { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public User? User { get; set; }

        //navigation
        public List<District> Districts { get; set; }

    }

}