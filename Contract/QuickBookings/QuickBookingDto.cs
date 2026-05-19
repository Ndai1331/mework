using System;
using System.ComponentModel.DataAnnotations;
using Core.Enum;

namespace Contract.QuickBookings
{
    public class QuickBookingDto
    {
        public Guid Id { get; set; } = Guid.Empty;
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public DateTime RegisterTime { get; set; } = DateTime.Now;

        public string IdentityNumberOrPassport { get; set; }
        public int YearOfBirth { get; set; }
        public int Gender { get; set; }
        public string? Address { get; set; }
        public string? LogInfomation { get; set; }
        public string? IpAddress { get; set; }
        public string? Token { get; set; }

        public string? UserName { get; set; }
        public Guid? UserId { get; set; } = Guid.Empty;


        public Guid? DoctorId { get; set; }
        public string? DoctorFullName { get; set; }

        public Guid? ServiceId { get; set; }
        public string? ServiceName { get; set; }


        public string? Note { get; set; }
        public string? ConfirmationNote { get; set; }
        public QuickBookingStatus Status { get; set; } = QuickBookingStatus.Pending;
        public bool IsDelete { get; set; } = false;

        public Guid? UserDate { get; set; } 
        public string? UserDateFullName { get; set; }

        public string? Campaign { get; set; }
        public string? Click { get; set; }

        public Guid? ModifiedUserId { get; set; }
        public Guid? CreatedUserId { get; set; }
    }
}