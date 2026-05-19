using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Patients
{
    public class PatientBMI
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public User? Patient { get; set; }
        public int Weight { get; set; } = 0;
        public int Height { get; set; } = 0;
        [Column(TypeName = "datetime2")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
