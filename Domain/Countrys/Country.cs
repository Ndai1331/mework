using Domain.Identity.Users;

namespace Domain.Countrys
{
    public class Country
    {
        public Country() 
        { 
            ODX = 0;
        }

        public Guid Id { get; set;}
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public  Guid? CreatedBy { get; set; }
        public string Code { get; set; }
        public string CountryCode { get; set; }
        public string Name { get; set; }
        public int ODX { get; set; }
        public List<User> Users { get; set; }
    }
}