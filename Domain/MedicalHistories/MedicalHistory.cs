using Domain.AppConfigs;
using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations;

namespace Domain.MedicalHistories
{
    public class MedicalHistory :BaseEntity
    {
        public MedicalHistory() 
        { 
            Date = DateTime.Now;
        }
        public new Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public DateTime Date { set; get; }
        [MaxLength(128)]
        public string DiseaseName { get; set; }
        [MaxLength(128)]
        public string Treatments { get; set; }
        [MaxLength(128)]
        public string Notes { get; set; }
        public User? User { get; set; }
        public Guid PatientId { get; set; }
        public User Patient { get; set; }
    }
}