using Domain.AppConfigs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enum;
using Domain.Identity.Users;
namespace Domain.QuickBookings
{
    public class QuickBooking 
    {
        public QuickBooking() 
        { 
            Status = QuickBookingStatus.Pending; // 1: Chưa xác nhận, 2: Đã xác nhận, 3: Đã hủy
            IsDelete = false;
        }

        [Key]
        public Guid Id { get; set; } = new Guid();
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        [ForeignKey("CreatedUserId")]
        public Guid? CreatedUserId { get; set; }
        public User? CreatedUser { get; set; }
        [ForeignKey("ModifiedUserId")]
        public Guid? ModifiedUserId { get; set; }
        public User? ModifiedUser { get; set; }
     
        public string FullName { get; set; }
        public string Phone { get; set; }
        public DateTime RegisterTime { get; set; }
        public string IdentityNumberOrPassport { get; set; }
        public int YearOfBirth { get; set; } = 0;
        public int Gender { get; set; } = 0;
        public string? Address { get; set; }
        public string? LogInfomation { get; set; }
        public string? IpAddress { get; set; }

        // Người đặt lịch reference tới tài khoản tạo hay chưa 
        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual Domain.Identity.Users.User? User { get; set; }

        public Guid? DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public virtual Domain.Identity.Users.User? Doctor { get; set; }

        public Guid? ServiceId { get; set; }
        [ForeignKey("ServiceId")]
        public virtual Domain.Services.Service? Service { get; set; }

        public string? Note { get; set; }
        public string? ConfirmationNote { get; set; }
        public QuickBookingStatus Status { get; set; } 
        public bool IsDelete { get; set; }
        public Guid? UserDate { get; set; } 
        [ForeignKey("UserDate")]
        public virtual Domain.Identity.Users.User? UserDateNavigation { get; set; }

        public string? Campaign { get; set; }
        public string? Click { get; set; }
    }
}