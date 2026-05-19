using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Patients
{
    public class PatientBloodPressure
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public User? Patient { get; set; }
        public int HATTMin { get; set; }
        public int HATTMax { get; set; }
        public int HATTrMin { get; set; }
        public int HATTrMax { get; set; }
        [Column(TypeName = "datetime2")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
