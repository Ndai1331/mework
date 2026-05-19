using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Patients
{
    public class PatientGlycemicIndex
    {
        public Guid Id { set; get; }
        public Guid PatientId { get; set; }
        public User? Patient { get; set; }
        public int Min { set; get; }
        public int Max { set; get; }
        public bool BeforeEating { set; get; }
        [Column(TypeName = "datetime2")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
