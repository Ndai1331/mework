using Domain.Identity.Users;

namespace Domain.BloodTypes
{
    public class BloodType
    {
        public BloodType() 
        { 
            ODX = 0;
        }

        public Guid Id { get; set;}
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public  Guid? CreatedBy { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public User? User { get; set; }
    }
    
}