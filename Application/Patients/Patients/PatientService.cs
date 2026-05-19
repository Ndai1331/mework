using Contract;
using Contract.Appointments;
using Contract.Identity.UserManager;
using Core.Const;
using Core.Exceptions;
using Domain.Identity.Roles;
using Domain.Identity.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SqlServ4r.Repository.Appointments;
using SqlServ4r.Repository.Districts;
using SqlServ4r.Repository.Provinces;
using SqlServ4r.Repository.RoleClaims;
using SqlServ4r.Repository.UserRoles;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.Wards;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Patients.Patients
{
    public class PatientService : ServiceBase, IPatientService, ITransientDependency
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly RoleClaimRepository _roleClaimRepository;
        private readonly UserRoleRepository _userRoleRepository;
        private readonly AppointmentRepository _appointmentRepository;
        private readonly ProvinceRepository _provinceRepository;
        private readonly DistrictRepository _districtRepository;
        private readonly WardRepository _wardRepository;
        private readonly UserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public PatientService(UserManager<User> userManager,
            RoleManager<Role> roleManager,
            RoleClaimRepository roleClaimRepository,
            UserRoleRepository userRoleRepository,
            UserRepository userRepository,
            AppointmentRepository appointmentRepository,
            ProvinceRepository provinceRepository,
            DistrictRepository districtRepository,
            WardRepository wardRepository,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _roleClaimRepository = roleClaimRepository;
            _userRoleRepository = userRoleRepository;
            _userRepository = userRepository;
            _appointmentRepository = appointmentRepository;
            _provinceRepository = provinceRepository;
            _districtRepository = districtRepository;
            _wardRepository = wardRepository;
            _configuration = configuration;
        }

        public async Task<ApiResponseBase<List<UserDto>>> GetListByRoles(UserFilterPagingModel filter)
        {
            ApiResponseBase<List<UserDto>> result = new ApiResponseBase<List<UserDto>>();

            try
            {
                var users = await _userRepository.GetListByRoles(filter);

                result.Data = ObjectMapper.Map<List<User>, List<UserDto>>(users);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<UserWithNavigationPropertiesDto>> GetWithNavigationProperties(Guid id)
        {
            ApiResponseBase<UserWithNavigationPropertiesDto> result = new ApiResponseBase<UserWithNavigationPropertiesDto>();

            try
            {
                result.Data = ObjectMapper.Map<UserWithNavigationProperties, UserWithNavigationPropertiesDto>(await _userRepository.GetWithNavigationProperties(id));

                if (result.Data != null)
                {
                    if(result.Data.User.ProvinceId != null)
                        result.Data.User.ProvinceName = _provinceRepository.GetQueryable().FirstOrDefault(x => x.Id == result.Data.User.ProvinceId)?.Name;
                     
                    if(result.Data.User.DistrictId != null)
                        result.Data.User.DistrictName = _districtRepository.GetQueryable().FirstOrDefault(x => x.Id == result.Data.User.DistrictId)?.Name;
                     
                    if(result.Data.User.WardId != null)
                        result.Data.User.WardName = _wardRepository.GetQueryable().FirstOrDefault(x => x.Id == result.Data.User.WardId)?.Name;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<UserDto>> CreateUserWithNavigationPropertiesAsync(CreateUserDto input)
        {
            ApiResponseBase<UserDto> result = new ApiResponseBase<UserDto>();

            try
            {
                var existedUser = await _userManager.FindByNameAsync(input.UserName);

                if (existedUser != null)
                {
                    throw new GlobalException("Đã tồn tại tài khoản trên hệ thống. Vui lòng liên hệ với quản trị viên dể kích hoạt tài khoản.", HttpStatusCode.BadRequest);
                }

                result.Data = await CreateAsync(input);
                await UpdateRolesForUser(input.UserName, input.Roles);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<UserDto>> UpdateUserWithNavigationPropertiesAsync(UpdateUserDto input, Guid id)
        {
            ApiResponseBase<UserDto> result = new ApiResponseBase<UserDto>();

            try
            {
                var item = await _userManager.FindByIdAsync(id.ToString());

                if (item == null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }

                if (item.UserName != input.UserName)
                {
                    var existedUser = await _userManager.FindByNameAsync(input.UserName);

                    if (existedUser != null)
                    {
                        throw new GlobalException("Đã tồn tại tài khoản trên hệ thống. Vui lòng liên hệ với quản trị viên dể kích hoạt tài khoản.", HttpStatusCode.BadRequest);
                    }
                }

                var user = ObjectMapper.Map(input, item);
                user.CreatedBy = item.CreatedBy;

                var UpdateUser = await _userManager.UpdateAsync(user);

                if (!UpdateUser.Succeeded)
                {
                    throw new GlobalException(UpdateUser.Errors?.FirstOrDefault()?.Description ?? string.Empty, HttpStatusCode.BadRequest);
                }

                if (input.IsSetPassword)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var reuslt = await _userManager.ResetPasswordAsync(user, token, input.Password);
                    if (!reuslt.Succeeded)
                    {
                        throw new GlobalException(reuslt.Errors?.FirstOrDefault()?.Description ?? string.Empty, HttpStatusCode.BadRequest);
                    }
                }

                await UpdateRolesForUser(user.UserName, input.Roles);

                result.Data = ObjectMapper.Map<User, UserDto>(item);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<UserDto>> DeleteAsync(Guid id)
        {
            ApiResponseBase<UserDto> result = new ApiResponseBase<UserDto>();

            try
            {
                var item = await _userManager.FindByIdAsync(id.ToString());
                if (item == null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }
                item.IsDelete = true;
                await _userRepository.UpdateAsync(item);

                result.Data = ObjectMapper.Map<UserDto>(item);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto input)
        {
            try
            {
                (input.PhoneNumber, input.UserCode, input.Email) =
                TrimText(input.PhoneNumber, input.UserCode, input.Email);
                if (input.AvatarURL.IsNullOrWhiteSpace())
                {
                    input.AvatarURL = _configuration["Media:DEFAULT_Avatar_URL"];
                }
                var user = ObjectMapper.Map<CreateUserDto, User>(input);

                var result = await _userManager.CreateAsync(user, input.Password);
                if (!result.Succeeded)
                {
                    throw new GlobalException(result.Errors?.FirstOrDefault()?.Description ?? string.Empty, HttpStatusCode.BadRequest);
                }

                return ObjectMapper.Map<User, UserDto>(user);

            }
            catch(Exception ex)
            {
                throw new GlobalException(ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<UserDto> UpdateAsync(UpdateUserDto input, Guid id)
        {

            (input.PhoneNumber, input.UserCode, input.Email) =
                TrimText(input.PhoneNumber, input.UserCode, input.Email);

            var item = await _userManager.FindByIdAsync(id.ToString());

            if (item == null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var user = ObjectMapper.Map(input, item);
            user.CreatedBy = input.CreatedBy == null || input.CreatedBy == Guid.Empty ? item.CreatedBy : input.CreatedBy;
            user.ModifiedBy = input.ModifiedBy == null || input.ModifiedBy == Guid.Empty ? item.ModifiedBy : input.ModifiedBy;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new GlobalException(result.Errors?.FirstOrDefault()?.Description ?? string.Empty, HttpStatusCode.BadRequest);
            }

            return ObjectMapper.Map<User, UserDto>(user);
        }

        public async Task UpdateRolesForUser(string userName, List<string> roles)
        {
            var user = await _userManager.FindByNameAsync(userName);
            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);
            await _userManager.AddToRolesAsync(user, roles);
        }

        private (string Phone, string Code, string? Email) TrimText(string phone, string code, string? email)
        {
            return (phone.Trim(), code.Trim(), email?.Trim());
        }



        public async Task<ApiResponseBase<List<AppointmentDto>>> GetListAppointmentByUserId(Guid patientId)
        {
            ApiResponseBase<List<AppointmentDto>> result = new ApiResponseBase<List<AppointmentDto>>();

            try
            {
                var appointments = (from a in _appointmentRepository.GetQueryable()
                                    join p in _userRepository.GetQueryable() on a.PatientId equals p.Id into ep
                                    from up in ep.DefaultIfEmpty()
                                    where a.PatientId == patientId
                                    select new AppointmentDto
                                    {
                                        Id = a.Id,
                                        PatientId = up.Id,
                                        PatientName = up.FirstName + " " + up.LastName,
                                        PatientPhone = up.PhoneNumber,
                                        Title = a.Title,
                                        TotalAmount = a.TotalAmount,
                                        PaymentStatus = a.PaymentStatus,
                                        Status = a.Status,
                                        MedicalCheckUpCode = a.MedicalCheckUpCode,
                                        AppointmentNotes = a.AppointmentNotes,
                                        AppointmentDate = a.AppointmentDate,
                                    });
                result.Data = await appointments.ToListAsync();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
