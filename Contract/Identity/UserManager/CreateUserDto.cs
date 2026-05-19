using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Contract.CustomAttribute;
using Contract.DoctorInfos;
using Contract.DoctorWorkHours;
using Core.Const;
using Core.Enum;
using Domain.BloodTypes;

// using Microsoft.AspNetCore.Http;

namespace Contract.Identity.UserManager
{
    public class CreateUserDto
    {
        public string UserName { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [RegularExpression(
            ContentRegularExpression.NAME,
            ErrorMessage = "First Name must be in text format"
        )]
        [MinLength(2, ErrorMessage = "First Name is at least 2 character")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        [RegularExpression(
            ContentRegularExpression.NAME,
            ErrorMessage = "Last Name must be in text format"
        )]
        [MinLength(2, ErrorMessage = "Last Name is at least 2 character")]
        public string LastName { get; set; }

        [MinLength(6)]
        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(
            ContentRegularExpression.PASSWORD,
            ErrorMessage = "Password must not have spaces"
        )]
        public string Password { get; set; }

        [Compare(nameof(Password))]
        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(
            ContentRegularExpression.PASSWORD,
            ErrorMessage = "PasswordConfirm must not have spaces"
        )]
        public string PasswordConfirm { get; set; }

        [Required(ErrorMessage = "User Code is required")]
        [MinLength(2, ErrorMessage = "User Code is at least 2 character")]
        public string UserCode { get; set; }

        public Gender Gender { get; set; }
        public DateTime DOB { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Phone Number is required")]
        [RegularExpression(
            ContentRegularExpression.NUMBER_PHONE,
            ErrorMessage = "Phone Number has to 10 number"
        )]
        public string PhoneNumber { get; set; }

        [RegularExpression(
            ContentRegularExpression.EMAIL,
            ErrorMessage = "Email has to @gmail.com format"
        )]
        public string? Email { get; set; }

        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }

        public List<string> Roles { get; set; } = new List<string>();

        public int? CompanyId { get; set; }
        public Guid? PositionId { get; set; }
        public string? AvatarURL { get; set; }
        public string? SignImgageUrl { get; set; }

        public string? SignKey { get; set; }
        public string? SignSecrect { get; set; }
        public List<Guid> DepartmentIds { get; set; } = new List<Guid>();

        public CreateUpdateDoctorInfoDto DoctorInfo { get; set; } = new CreateUpdateDoctorInfoDto();
        public List<Guid> SpecialtyIds { get; set; } = new List<Guid>();
        public List<Guid> ServiceIds { get; set; } = new List<Guid>();
        public List<CreateUpdateDoctorWorKHourDto> DoctorWorkHours { get; set; } =
            new List<CreateUpdateDoctorWorKHourDto>();

        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }

        public Guid? BloodTypeId { set; get; }
        public string? CitizenIDNumber { get; set; }
        public Guid? CountryId { get; set; }
        public Guid? ProvinceId { get; set; }
        public Guid? DistrictId { get; set; }
        public Guid? WardId { get; set; }
        public string? Address { get; set; }
        public Guid? DependsId { get; set; }
        public int? Relationship { get; set; }
        public int ODX { get; set; }

    }
}
