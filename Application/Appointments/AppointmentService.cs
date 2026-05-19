using Application.Identity.UserManager;
using Application.PushNotificationServices;
using Contract;
using Contract.Appointments;
using Contract.AppointmentServices;
using Contract.PushNotifications;
using Contract.Services;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.Appointments;
using Domain.Identity.Roles;
using Domain.Identity.Users;
using Domain.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using SqlServ4r.Helper;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.Appointments;
using SqlServ4r.Repository.NotificationHistories;
using SqlServ4r.Repository.Services;
using SqlServ4r.Repository.UserRoles;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.UserTokens;
using System.Linq.Dynamic.Core;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Appointments
{
    public class AppointmentService : ServiceBase, IAppointmentService, ITransientDependency
    {
        private readonly ServiceRepository _serviceRepository;
        private readonly AppointmentRepository _appointmentRepository;
        private readonly AppointmentServiceRepository _appointmentServiceRepository;
        private readonly AppointmentPaymentRepository _appointmentPaymentRepository;
        private readonly UserRepository _userRepository;
        private readonly UserRoleRepository _userRoleRepository;
        private readonly UserTokenRepository _userTokenRepository;
        private readonly RoleManager<Role> _roleManager;
        private readonly AppConfigRepository _appConfigRepository;
        private readonly NotificationHistoryRepository _notificationHistoryRepository;
        private readonly UserManagerService _userManagerService;
        private readonly PushNotificationService _pushNotificationService;

        public AppointmentService(AppointmentRepository appointmentRepository,
            UserRepository userRepository,
            UserRoleRepository userRoleRepository,
            UserTokenRepository userTokenRepository,
            ServiceRepository serviceRepository,
            RoleManager<Role> roleManager,
            AppointmentServiceRepository appointmentServiceRepository,
            AppointmentPaymentRepository appointmentPaymentRepository,
            NotificationHistoryRepository notificationHistoryRepository,
            UserManagerService userManagerService,
            AppConfigRepository appConfigRepository,
            PushNotificationService pushNotificationService
            )
        {
            _roleManager = roleManager;
            _userRoleRepository = userRoleRepository;
            _userTokenRepository = userTokenRepository;
            _serviceRepository = serviceRepository;
            _appointmentServiceRepository = appointmentServiceRepository;
            _userManagerService = userManagerService;
            _appointmentPaymentRepository = appointmentPaymentRepository;
            _appointmentRepository = appointmentRepository;
            _userRepository = userRepository;
            _notificationHistoryRepository = notificationHistoryRepository;
            _appConfigRepository = appConfigRepository;
            _pushNotificationService = pushNotificationService;
        }


        public async Task<ApiResponseBase<AppointmentDto>> CreateAsync(CreateAppointmentDto input)
        {
            ApiResponseBase<AppointmentDto> result = new ApiResponseBase<AppointmentDto>();
            try
            {
                var appointment = ObjectMapper.Map<CreateAppointmentDto, Appointment>(input);
                await _appointmentRepository.AddAsync(appointment);

                if (input.ServiceIds != null && input.ServiceIds.Count > 0)
                {
                    List<Domain.AppointmentServices.AppointmentService> appointmentServices = new List<Domain.AppointmentServices.AppointmentService>();
                    var services = await _serviceRepository.GetQueryable().Where(x => input.ServiceIds.Any(a => a == x.Id)).ToListAsync();
                    foreach (var serviceId in input.ServiceIds)
                    {
                        appointmentServices.Add(new Domain.AppointmentServices.AppointmentService()
                        {
                            Appointment = appointment,
                            AppointmentId = appointment.Id,
                            ServiceId = serviceId,
                            Charges = services.FirstOrDefault(x => x.Id == serviceId).Charges,
                            DoctorId = input.DoctorId
                        });
                    }
                    appointment.TotalAmount = services.Sum(x => x.Charges);
                    await _appointmentServiceRepository.AddRangeAsync(appointmentServices);
                    await _appointmentRepository.UpdateAsync(appointment);
                }

                Domain.AppointmentPayments.AppointmentPayment appointmentPayment = new Domain.AppointmentPayments.AppointmentPayment()
                {
                    PaymentNotes = input.PaymentNotes,
                    TotalAmount = 0,
                    PaymentMethods = input.PaymentMethods,
                    Appointment = appointment,
                    AppointmentId = appointment.Id,
                };
                await _appointmentPaymentRepository.AddAsync(appointmentPayment);

                result.Data = ObjectMapper.Map<Appointment, AppointmentDto>(appointment);

                //send noti to user have cs roles
                var roleCSId = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Code == RoleClaimEnum.CS.ToString());
                var roles = new List<Guid>() { roleCSId.Id };
                var patient = await _userRepository.FirstOrDefaultAsync(x => x.Id == input.PatientId);

                await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                {
                    PushNotificationType = PushNotificationType.Firebase,
                    EntityId = appointment.Id,
                    Entity = EntityEnum.Appointment.ToString(),
                    Title = NotificationForApp.NotificationTitle["Appoinment"],
                    Content = NotificationForApp.NotificationContent["AppoinmentNew"]
                    + " | " + appointment.AppointmentDate + " | " + (patient != null ? patient.FirstName + " " + patient.LastName : ""),
                    Roles = roles
                });



            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }


        public async Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, Guid id)
        {
            ApiResponseBase<AppointmentDto> result = new ApiResponseBase<AppointmentDto>();

            try
            {
                var item = await _appointmentRepository.GetQueryable().Include(x => x.AppointmentServices).FirstOrDefaultAsync(x => x.Id == id);

                if (item is null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }

                item.PaymentStatus = input.PaymentStatus;
                item.Status = input.Status;
                item.AppointmentNotes = input.Note;


                if (input.DoctorId != item.AppointmentServices.FirstOrDefault().DoctorId)
                {
                    foreach (var doctor in item.AppointmentServices)
                    {
                        if (input.DoctorId == Guid.Empty || input.DoctorId == null)
                        {
                            doctor.DoctorId = null;
                            doctor.Doctor = null;
                        }
                        else
                        {
                            doctor.DoctorId = input.DoctorId;
                        }
                    }

                    _appointmentServiceRepository.UpdateRange(item.AppointmentServices);
                }

                await _appointmentRepository.UpdateAsync(item);


                //send noti to customer
                //var roleCSId = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Code == RoleClaimEnum.CS.ToString());
                //var roles = new List<Guid>() { roleCSId.Id };

                result.Data = ObjectMapper.Map<Appointment, AppointmentDto>(item);

                await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                {
                    PushNotificationType = PushNotificationType.Firebase,
                    EntityId = item.Id,
                    Entity = EntityEnum.Appointment.ToString(),
                    Title = NotificationForApp.NotificationTitle["Appoinment"],
                    Content = NotificationForApp.NotificationContent["AppoinmentUpdate"],
                    Users = new List<Guid> { item.PatientId }
                });
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;

        }

        public async Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, string transactionId)
        {
            ApiResponseBase<AppointmentDto> result = new ApiResponseBase<AppointmentDto>();

            try
            {
                var item = await _appointmentRepository
                    .GetQueryable()
                    .Include(x => x.AppointmentServices)
                    .Include(x => x.AppointmentPayments)
                    .FirstOrDefaultAsync(x =>
                        !string.IsNullOrEmpty(x.TransactionId)
                        && !string.IsNullOrEmpty(transactionId)
                        && x.TransactionId.Equals(transactionId)
                    );

                if (item is null)
                {
                    throw new GlobalException("Transaction could not be found!", HttpStatusCode.BadRequest);
                }

                item.PaymentStatus = input.PaymentStatus;
                item.Status = input.Status;

                if (!string.IsNullOrEmpty(input.MedicalCheckUpCode))
                    item.MedicalCheckUpCode = input.MedicalCheckUpCode;

                if (input.DoctorId != null && input.DoctorId != Guid.Empty && input.DoctorId != item.AppointmentServices.FirstOrDefault()?.DoctorId)
                {
                    foreach (var doctor in item.AppointmentServices)
                    {
                        doctor.DoctorId = input.DoctorId;
                    }

                    _appointmentServiceRepository.UpdateRange(item.AppointmentServices);
                }

                if (item.AppointmentPayments.Any())
                {
                    var appointPayment = item.AppointmentPayments.OrderByDescending(x => x.ModifiedDate).FirstOrDefault();
                    if (appointPayment != null)
                    {
                        if (item.PaymentStatus == PaymentStatusType.Paid)
                            appointPayment.TotalAmount = item.TotalAmount;
                        appointPayment.PaymentNotes = input.Note;
                        appointPayment.ModifiedDate = DateTime.Now;

                        await _appointmentPaymentRepository.UpdateAsync(appointPayment);
                    }
                }

                await _appointmentRepository.UpdateAsync(item);

                //send noti to user have cs roles
                var roleCSId = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Code == RoleClaimEnum.CS.ToString());
                if (roleCSId != null)
                {
                    var roles = new List<Guid>() { roleCSId.Id };
                    await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                    {
                        PushNotificationType = PushNotificationType.Firebase,
                        EntityId = item.Id,
                        Entity = EntityEnum.Appointment.ToString(),
                        Title = NotificationForApp.NotificationTitle["Appoinment"],
                        Content = NotificationForApp.NotificationContent["AppoinmentUpdate"],
                        Roles = roles
                    });
                }

                result.Data = ObjectMapper.Map<Appointment, AppointmentDto>(item);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;

        }

        public async Task<ApiResponseBase<AppointmentDto>> DeleteAsync(Guid id)
        {
            ApiResponseBase<AppointmentDto> result = new ApiResponseBase<AppointmentDto>();

            try
            {
                var appointment = await _appointmentRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (appointment is null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }
                appointment.IsDeleted = true;
                await _appointmentRepository.UpdateAsync(appointment);
                result.Data = ObjectMapper.Map<Appointment, AppointmentDto>(appointment);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
        public async Task<ApiResponseBase<List<AppointmentDto>>> GetListAsync(BaseFilterByDateTimeDto filters)
        {
            ApiResponseBase<List<AppointmentDto>> result = new ApiResponseBase<List<AppointmentDto>>();

            try
            {
                var appointments = (from a in _appointmentRepository.GetQueryable()
                                    join p in _userRepository.GetQueryable() on a.PatientId equals p.Id into ep
                                    from up in ep.DefaultIfEmpty()

                                    join s in _appointmentServiceRepository.GetQueryable() on a.Id equals s.AppointmentId into sv
                                    from svs in sv.OrderBy(x => x.Id).Take(1).DefaultIfEmpty() // Chỉ lấy AppointmentService đầu tiên

                                    where a.AppointmentDate >= filters.FromDate && a.AppointmentDate <= filters.ToDate && !a.IsDeleted
                                    && (filters.DoctorId != null ? svs.DoctorId == filters.DoctorId : true)
                                    && (filters.PatientId != null ? a.PatientId == filters.PatientId : true)
                                    && (filters.BookingStatus != null ? a.Status == filters.BookingStatus : true)
                                    && (filters.PaymentStatus != null ? a.PaymentStatus == filters.PaymentStatus : true)
                                    select new AppointmentDto
                                    {
                                        Id = a.Id,
                                        PatientId = up.Id,
                                        DoctorId = svs.Doctor != null ? svs.Doctor.Id : Guid.Empty,
                                        DoctorInfo = new Contract.Identity.UserManager.UserDto()
                                        {
                                            Id = svs.Doctor != null ? svs.Doctor.Id : Guid.Empty,
                                            FullName = svs.Doctor != null ? svs.Doctor.FirstName + " " + svs.Doctor.LastName : "",
                                            PhoneNumber = svs.Doctor != null ? svs.Doctor.PhoneNumber : "",
                                            Email = svs.Doctor != null ? svs.Doctor.Email : "",
                                        },

                                        PatientName = up.FirstName + " " + up.LastName,
                                        PatientPhone = up.PhoneNumber,
                                        PatientInfo = new Contract.Identity.UserManager.UserDto()
                                        {
                                            Id = up.Id,
                                            FullName = up.FirstName + " " + up.LastName,
                                            PhoneNumber = up.PhoneNumber,
                                            Email = up.Email,
                                        },
                                        Campaign = a.Campaign,
                                        Click = a.Click,
                                        Title = a.Title,
                                        TotalAmount = a.TotalAmount,
                                        PaymentStatus = a.PaymentStatus,
                                        Status = a.Status,
                                        MedicalCheckUpCode = a.MedicalCheckUpCode,
                                        AppointmentNotes = a.AppointmentNotes,
                                        AppointmentDate = a.AppointmentDate,
                                    }).OrderByDescending(x => x.AppointmentDate).Skip(filters.Skip).Take(filters.Take);
                result.Data = await appointments.ToListAsync();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<AppointmentDto>> GetByIdAsync(Guid id)
        {
            ApiResponseBase<AppointmentDto> result = new ApiResponseBase<AppointmentDto>();

            try
            {
                var services = await _appointmentServiceRepository.GetQueryable().Include(x => x.Service).Include(x => x.Doctor).Where(x => x.AppointmentId == id).ToListAsync();
                var payments = await _appointmentPaymentRepository.GetQueryable().Where(x => x.AppointmentId == id).FirstOrDefaultAsync();

                User? doctor = null;
                if (services != null && services.Any())
                    doctor = services.FirstOrDefault()?.Doctor;

                var query = (from a in _appointmentRepository.GetQueryable()
                             join p in _userRepository.GetQueryable() on a.PatientId equals p.Id into ep
                             from up in ep.DefaultIfEmpty()
                             where a.Id == id && up != null
                             select new AppointmentDto
                             {
                                 Id = a.Id,
                                 Title = a.Title,
                                 TotalAmount = a.TotalAmount,
                                 PaymentStatus = a.PaymentStatus,
                                 Status = a.Status,
                                 MedicalCheckUpCode = a.MedicalCheckUpCode,
                                 AppointmentNotes = a.AppointmentNotes,
                                 AppointmentDate = a.AppointmentDate,
                                 PatientId = a.PatientId,
                                 TransactionId = a.TransactionId,
                                 CreatedDate = a.CreatedDate,
                                 PatientInfo = new Contract.Identity.UserManager.UserDto()
                                 {
                                     Id = up.Id,
                                     FullName = up.FirstName + " " + up.LastName,
                                     PhoneNumber = up.PhoneNumber,
                                     Email = up.Email,
                                     Address = up.Address,
                                     UserCode = up.UserCode
                                 },
                                 Campaign = a.Campaign,
                                 Click = a.Click,
                                 DoctorId = doctor != null ? doctor.Id : Guid.Empty,
                                 DoctorInfo = new Contract.Identity.UserManager.UserDto()
                                 {
                                     Id = doctor != null ? doctor.Id : Guid.Empty,
                                     FullName = doctor != null ? doctor.FirstName + " " + doctor.LastName : "",
                                     PhoneNumber = doctor != null ? doctor.PhoneNumber : "",
                                     Email = doctor != null ? doctor.Email : "",
                                 },
                                 Services = services != null && services.Count > 0 ? ObjectMapper.Map<List<Domain.AppointmentServices.AppointmentService>, List<AppointmentServiceDto>>(services) : new List<AppointmentServiceDto>(),
                                 AppointmentPayment = payments != null ? ObjectMapper.Map<Domain.AppointmentPayments.AppointmentPayment, AppointmentPaymentDto>(payments) : new AppointmentPaymentDto()

                             });
                var appointment = await query.FirstOrDefaultAsync();
                result.Data = appointment;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }

        public async Task<ApiResponseBase<List<AppointmentServiceDto>>> GetServiceAppointment(Guid appointmentId)
        {
            ApiResponseBase<List<AppointmentServiceDto>> result = new ApiResponseBase<List<AppointmentServiceDto>>();

            try
            {
                var appointmentServices = (from a in _appointmentServiceRepository.GetQueryable().Include(x => x.Service)
                                           where a.AppointmentId == appointmentId
                                           select new AppointmentServiceDto
                                           {
                                               AppointmentId = a.AppointmentId,
                                               Charges = a.Charges,
                                               Service = ObjectMapper.Map<Service, ServiceDto>(a.Service)
                                           });
                result.Data = await appointmentServices.ToListAsync();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }




        public async Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters)
        {
            ApiResponseBase<byte[]> result = new ApiResponseBase<byte[]>();
            try
            {
                filters.Skip = 0;
                filters.Take = int.MaxValue;
                var appointments = await GetListAsync(filters);
                var appointmentResult = appointments.Data.Select(x => new AppointmentExportDto
                {
                    Id = x.Id,
                    PatientName = x.PatientName,
                    TotalAmount = x.TotalAmount,
                    AppointmentDate = x.AppointmentDate.ToString("dd/MM/yyyy"),
                    Status = x.Status.ToString(),
                    PaymentStatus = x.PaymentStatus.ToString(),
                    Campaign = x.Campaign,
                    Click = x.Click,
                });
                // Generate Excel content
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add(
                    DateTime.Now.ToString("yyyy-MM-dd")
                );
                ws.Cells["A1"].LoadFromCollection(appointmentResult, true, TableStyles.Light1);

                result.Data = pack.GetAsByteArray();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

    }
}