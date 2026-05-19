using Contract;
using Contract.DoctorInfos;
using Contract.Identity.UserManager;
using Contract.UnitStatistics;
using Core.Enum;
using Domain.DoctorInfos;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using SqlServ4r.Repository.UserTokens;
using System.Security.Cryptography.Xml;
using Volo.Abp.DependencyInjection;
using static System.Net.Mime.MediaTypeNames;

namespace SqlServ4r.Repository.DoctorInfos
{
    public class DoctorInfoRepository : GenericRepository<DoctorInfo, Guid>, ITransientDependency, IDoctorInfoRepository
    {
        public DoctorInfoRepository([NotNull] DreamContext context) : base(context)
        {
        }

        public async Task<List<DoctorInfo>> GetListByRoles(DoctorInfoFilterPagingDto? paging = null)
        {
            var query = from doctorInfo in _context.DoctorInfos.AsNoTracking().AsQueryable().Include(x => x.Doctor).Include(x => x.ImageFile)
                        where _context.UserRoles.AsNoTracking().Count(x => _context.Roles.AsNoTracking().Any(s => s.Name == RoleClaimEnum.DOCTOR.ToString()) && x.UserId == doctorInfo.DoctorId) > 0
                            && doctorInfo.Doctor.IsDelete == false
                            && doctorInfo.Id != Guid.Empty
                            && (
                                paging != null
                                ? (
                                    (paging.DoctorInfoId != null && paging.DoctorInfoId != Guid.Empty ? doctorInfo.Id == paging.DoctorInfoId : true)
                                    && (paging.UserId != null && paging.UserId != Guid.Empty ? doctorInfo.DoctorId == paging.UserId : true)
                                    && (paging.SpecialtyId != null && paging.SpecialtyId != Guid.Empty ? _context.DoctorSpecialties.AsNoTracking().Where(x => x.SpecialtyId == paging.SpecialtyId && x.DoctorId == doctorInfo.DoctorId).Any() : true)
                                    && (!string.IsNullOrEmpty(paging.FilterText) ? (doctorInfo.Doctor.FirstName + " " + doctorInfo.Doctor.LastName).Contains(paging.FilterText) : true)
                                )
                                : true
                            )
                        select doctorInfo;

            if (paging != null && paging.Take > 0)
            {
                return await query.Skip(paging.Skip).Take(paging.Take).ToListAsync();
            }

            return await query.ToListAsync();
        }

        public async Task<List<DoctorInfoWithNavigation>> GetListWithNavigationProperties(DoctorInfoFilterPagingDto? paging = null)
        {

            var query = from d in _context.Users.AsQueryable().Where(x => !x.IsDelete)

                        join d_r in _context.UserRoles.AsQueryable().Where(x => _context.Roles.AsNoTracking().FirstOrDefault(s => s.Name == RoleClaimEnum.DOCTOR.ToString()).Id == x.RoleId)
                        on d.Id equals d_r.UserId

                        //into d_rs from drss in d_rs.DefaultIfEmpty()

                        join d_i in _context.DoctorInfos.AsQueryable().Include(x => x.ImageFile).Include(x => x.Doctor)
                        on d.Id equals d_i.DoctorId
                        into d_is
                        from diss in d_is.DefaultIfEmpty()
                        where (
                                paging != null
                                ? (
                                    (paging.DoctorInfoId != null && paging.DoctorInfoId != Guid.Empty ? (diss != null ? diss.Id == paging.DoctorInfoId : true) : true)
                                    && (paging.UserId != null && paging.UserId != Guid.Empty ? d.Id == paging.UserId : true)
                                    && (paging.SpecialtyId != null && paging.SpecialtyId != Guid.Empty ? _context.DoctorSpecialties.AsNoTracking().Where(x => x.SpecialtyId == paging.SpecialtyId && x.DoctorId == d.Id).Any() : true)
                                    && (!string.IsNullOrEmpty(paging.FilterText) ? (d.FirstName + " " + d.LastName).Contains(paging.FilterText) : true)
                                    && (diss != null ? diss.Id != Guid.Empty : true)
                                )
                                : true
                            )
                        select new DoctorInfoWithNavigation
                        {
                            User = d,
                            DoctorInfo = diss,
                            UserReviews = _context.UserReviews.AsNoTracking().AsQueryable().Where(x => x.ReviewedPersonId == d.Id).ToList(),
                            DoctorSpecialties = _context.DoctorSpecialties.AsNoTracking().AsQueryable().Where(x => x.DoctorId == d.Id).ToList(),
                            DoctorServices = _context.DoctorServices.AsNoTracking().AsQueryable().Where(x => x.DoctorId == d.Id).ToList(),
                            Position = _context.Positions.AsNoTracking().FirstOrDefault(x => x.Id == d.PositionId),
                            Departments = (from department in _context.Departments
                                           join departmentUser in _context.UserDepartments
                                           on department.Id equals departmentUser.DepartmentId
                                           where departmentUser.UserId == d.Id
                                           select department).ToList()
                        };

            //      var query = from doctorInfo in _context.DoctorInfos.AsNoTracking().AsQueryable().Include(x => x.Doctor).Include(x => x.ImageFile)
            //where _context.UserRoles.AsNoTracking().Count(x => _context.Roles.AsNoTracking().Any(s => s.Name == RoleClaimEnum.DOCTOR.ToString()) && x.UserId == doctorInfo.DoctorId) > 0
            //	&& doctorInfo.Doctor.IsDelete == false
            //                      && (
            //                          paging != null
            //                          ? (
            //                              (paging.DoctorInfoId != null && paging.DoctorInfoId != Guid.Empty ? doctorInfo.Id == paging.DoctorInfoId : true)
            //                              && (paging.UserId != null && paging.UserId != Guid.Empty ? doctorInfo.DoctorId == paging.UserId : true)
            //                              && (paging.SpecialtyId != null && paging.SpecialtyId != Guid.Empty ? _context.DoctorSpecialties.AsNoTracking().Where(x => x.SpecialtyId == paging.SpecialtyId && x.DoctorId == doctorInfo.DoctorId).Any() : true)
            //                              && (!string.IsNullOrEmpty(paging.FilterText) ? (doctorInfo.Doctor.FirstName + " " + doctorInfo.Doctor.LastName).Contains(paging.FilterText) : true)
            //                          )
            //                          : true
            //                      )
            //                  select new DoctorInfoWithNavigation
            //                  {
            //	DoctorInfo = doctorInfo,
            //	DoctorSpecialties = _context.DoctorSpecialties.AsNoTracking().AsQueryable().Where(x => x.DoctorId == doctorInfo.DoctorId).ToList(),
            //	DoctorServices = _context.DoctorServices.AsNoTracking().AsQueryable().Where(x => x.DoctorId == doctorInfo.DoctorId).ToList(),
            //	Position = _context.Positions.AsNoTracking().FirstOrDefault(x => x.Id == doctorInfo.Doctor.PositionId),
            //	Departments = (from department in _context.Departments
            //				   join departmentUser in _context.UserDepartments
            //				   on department.Id equals departmentUser.DepartmentId
            //				   where departmentUser.UserId == doctorInfo.DoctorId
            //				   select department).ToList()
            //};

            if (paging != null && paging.Take > 0)
            {
                return await query.Skip(paging.Skip).Take(paging.Take).ToListAsync();
            }

            return await query.ToListAsync();
        }
        
        
        
        
        public async Task<DoctorInfo> GetById(Guid id)
        {
            return await _context.DoctorInfos.AsNoTracking().AsQueryable().Include(x => x.Doctor).Include(x => x.ImageFile).FirstOrDefaultAsync(x => x.Id == id);
        }
        
        
        public async Task<List<DoctorInfoWithNavigation>> GetListWithNavigation2Properties(DoctorInfoFilterPagingDto? paging = null)
        {
            IQueryable<DoctorInfoWithNavigation>? query = from doctorInfo in _context.DoctorInfos
                    .AsNoTracking()
                    .AsQueryable()
                    .OrderBy(x => x.ODX)
                    .Include(x => x.Doctor)
                    .Include(x => x.ImageFile)
                      where _context.UserRoles.AsNoTracking().Count(x => _context.Roles.AsNoTracking().Any(s => s.Name == RoleClaimEnum.DOCTOR.ToString()) && x.UserId == doctorInfo.DoctorId) > 0
                          && doctorInfo.Doctor.IsDelete == false
                          && doctorInfo.Doctor.IsActive
                          && (
                              paging != null
                              ? (
                                  (paging.DoctorInfoId != null && paging.DoctorInfoId != Guid.Empty ? doctorInfo.Id == paging.DoctorInfoId : true)
                                  && (paging.UserId != null && paging.UserId != Guid.Empty ? doctorInfo.DoctorId == paging.UserId : true)
                                  && (paging.SpecialtyId != null && paging.SpecialtyId != Guid.Empty ? _context.DoctorSpecialties.AsNoTracking().AsQueryable().Where(x => x.SpecialtyId == paging.SpecialtyId && x.DoctorId == doctorInfo.DoctorId).Any() : true)
                                  && (
                                      !string.IsNullOrEmpty(paging.FilterText)
                                      ? (
                                          paging.FilterEnum == WebDoctorFilterEnum.Doctor
                                          ? (doctorInfo.Doctor.FirstName + " " + doctorInfo.Doctor.LastName).Contains(paging.FilterText)
                                          : (doctorInfo.Doctor.DoctorServices.Any(x => !string.IsNullOrEmpty(x.Service.Name) && x.Service.Name.Contains(paging.FilterText)))
                                      )
                                      : true
                                  )
                              )
                              : true
                          )
                      select new DoctorInfoWithNavigation
                      {
                          DoctorInfo = doctorInfo,
                          DoctorSpecialties = _context.DoctorSpecialties.AsNoTracking().AsQueryable().Where(x => x.DoctorId == doctorInfo.DoctorId).Include(x => x.Specialty).OrderBy(x => x.Specialty.ODX).ToList(),
                          DoctorServices = paging != null && paging.UserId != null && paging.UserId != Guid.Empty ? _context.DoctorServices.AsNoTracking().AsQueryable().Where(x => x.DoctorId == doctorInfo.DoctorId).Include(x => x.Service).ThenInclude(x => x.ImageFile).OrderBy(x => x.Service.ODX).ToList() : null,
                          UserReviews = _context.UserReviews.AsNoTracking().AsQueryable().Where(x => x.ReviewedPersonId == doctorInfo.DoctorId).ToList(),
                          AppointmentCount = _context.Appointments.AsNoTracking().AsQueryable().Count(x => _context.AppointmentServices.AsNoTracking().AsQueryable().Any(s => s.DoctorId == doctorInfo.DoctorId && s.AppointmentId == x.Id))
                      };

            if (paging != null && paging.Take > 0)
            {
                return await query.Skip(paging.Skip).Take(paging.Take).ToListAsync();
            }

            return await query.ToListAsync();
        }

        public async Task<DoctorSearchResultWithNavigationDto> GetListWithNavigation2PropertiesAndPaging(DoctorInfoFilterPagingDto? paging = null)
        {
            DoctorSearchResultWithNavigationDto result = new DoctorSearchResultWithNavigationDto();

            IQueryable<DoctorInfoWithNavigation>? query = from doctorInfo in _context.DoctorInfos
                    .AsNoTracking()
                    .AsQueryable()
                    .OrderBy(x => x.ODX)
                    .Include(x => x.Doctor)
                    .Include(x => x.ImageFile)
                                                          where _context.UserRoles.AsNoTracking().Count(x => _context.Roles.AsNoTracking().Any(s => s.Name == RoleClaimEnum.DOCTOR.ToString()) && x.UserId == doctorInfo.DoctorId) > 0
                                                              && doctorInfo.Doctor.IsDelete == false
                                                              && doctorInfo.Doctor.IsActive
                                                              && (
                                                                  paging != null
                                                                  ? (
                                                                      (paging.DoctorInfoId != null && paging.DoctorInfoId != Guid.Empty ? doctorInfo.Id == paging.DoctorInfoId : true)
                                                                      && (paging.UserId != null && paging.UserId != Guid.Empty ? doctorInfo.DoctorId == paging.UserId : true)
                                                                      && (paging.SpecialtyId != null && paging.SpecialtyId != Guid.Empty ? _context.DoctorSpecialties.AsNoTracking().AsQueryable().Where(x => x.SpecialtyId == paging.SpecialtyId && x.DoctorId == doctorInfo.DoctorId).Any() : true)
                                                                      && (
                                                                          !string.IsNullOrEmpty(paging.FilterText)
                                                                          ? (
                                                                              paging.FilterEnum == WebDoctorFilterEnum.Doctor
                                                                              ? (doctorInfo.Doctor.FirstName + " " + doctorInfo.Doctor.LastName).Contains(paging.FilterText)
                                                                              : (_context.DoctorSpecialties.AsNoTracking().AsQueryable().Include(x => x.Specialty).Where(x => x.DoctorId == doctorInfo.DoctorId && !string.IsNullOrEmpty(x.Specialty.Name) && x.Specialty.Name.Contains(paging.FilterText)).Any())
                                                                          )
                                                                          : true
                                                                      )
                                                                  )
                                                                  : true
                                                              )
                                                          select new DoctorInfoWithNavigation
                                                          {
                                                              DoctorInfo = doctorInfo,
                                                              DoctorSpecialties = _context.DoctorSpecialties.AsNoTracking().AsQueryable().Where(x => x.DoctorId == doctorInfo.DoctorId).Include(x => x.Specialty).OrderBy(x => x.Specialty.ODX).ToList(),
                                                              DoctorServices = paging != null && paging.UserId != null && paging.UserId != Guid.Empty ? _context.DoctorServices.AsNoTracking().AsQueryable().Where(x => x.DoctorId == doctorInfo.DoctorId).Include(x => x.Service).OrderBy(x => x.Service.ODX).ToList() : null,
                                                              UserReviews = _context.UserReviews.AsNoTracking().AsQueryable().Where(x => x.ReviewedPersonId == doctorInfo.DoctorId).ToList(),
                                                              AppointmentCount = _context.Appointments.AsNoTracking().AsQueryable().Count(x => _context.AppointmentServices.AsNoTracking().AsQueryable().Any(s => s.DoctorId == doctorInfo.DoctorId && s.AppointmentId == x.Id))
                                                          };

            result.TotalItems = query.Count();

            if (paging != null && paging.Take > 0)
            {
                result.Items = await query.Skip(paging.Skip).Take(paging.Take).ToListAsync();
            }
            else
            {
                result.Items = await query.ToListAsync();
            }

            return result;
        }

        public async Task<ReportDashBoardDto> GetDataDashBoard(BaseFilterByDateTimeDto filter)
        {
            ReportDashBoardDto result = new ReportDashBoardDto();

            var totalPatientActive = await (from user in _context.Users.Where(x => !x.IsDelete && x.IsActive)
                                            where _context.UserRoles.AsNoTracking().Count(x => _context.Roles.AsNoTracking().Any(s => s.Name == RoleClaimEnum.PATIENT.ToString()) && x.UserId == user.Id) > 0
                                            select new UserBasicInfoDto()
                                            {
                                                Id = user.Id,
                                                CreatedDate = user.CreatedDate
                                            }).ToListAsync();

            var totalDoctorActive = await (from doctorInfo in _context.DoctorInfos.AsNoTracking().AsQueryable().Include(x => x.Doctor)
                                           where _context.UserRoles.AsNoTracking().Count(x => _context.Roles.AsNoTracking().Any(s => s.Name == RoleClaimEnum.DOCTOR.ToString()) && x.UserId == doctorInfo.DoctorId) > 0
                                               && !doctorInfo.Doctor.IsDelete
                                               && doctorInfo.Doctor.IsActive
                                           select doctorInfo).CountAsync();

            var totalServiceActive = await (from service in _context.Services.AsNoTracking().AsQueryable().Where(x => !x.IsDeleted)
                                            select service).CountAsync();

            var appointment = await _context.Appointments
                .Include(x => x.AppointmentServices)
                .Where(x => x.AppointmentDate >= filter.FromDate && x.AppointmentDate <= filter.ToDate).ToListAsync();

            result.TotalPatient = totalPatientActive.Count();
            result.TotalDoctor = totalDoctorActive;
            result.TotalService = totalServiceActive;
            result.TotalAppointment = appointment.Count();
            result.TotalAmount = appointment.Sum(x => x.TotalAmount);

            result.Data = new List<Contract.UnitStatistics.DataItem>();
            result.Top10Doctor = await _context.AppointmentServices
                    .AsQueryable().Include(x => x.Doctor)
                    .GroupBy(q => q.DoctorId)
                    .OrderByDescending(gp => gp.Count())
                    .Take(10)
                    .Select(g => new DoctorInfoWithNavigationDto
                    {
                        User = new UserDto()
                        {
                            Id = g.Key.Value,
                            AvatarURL = g.FirstOrDefault(x => x.DoctorId == g.Key.Value).Doctor.AvatarURL,
                            FirstName = g.FirstOrDefault(x => x.DoctorId == g.Key.Value).Doctor.FirstName,
                            LastName = g.FirstOrDefault(x => x.DoctorId == g.Key.Value).Doctor.LastName
                        },
                        AppointmentCount = g.Count()
                    }).ToListAsync();

            var monthlist = new List<string>();
            string format = "MM/yyyy";

            for (var d = filter.FromDate; d <= filter.ToDate; d = d.AddMonths(1))
            {
                monthlist.Add(d.ToString(format));
            }
            var patientInRangeFromDateToDate = totalPatientActive.Where(x => x.CreatedDate >= filter.FromDate && x.CreatedDate <= filter.ToDate).ToList();

            foreach (var date in monthlist)
            {
                var monthYear = date.IndexOf('/') > 0 ? date.Split(new[] { '/' }) : date.Split(new[] { '-' });

                result.Data.Add(new DataItem
                {
                    LabelWithValue = date,
                    Value = patientInRangeFromDateToDate.Count(x => x.CreatedDate.Month == int.Parse(monthYear[0]) && x.CreatedDate.Year == int.Parse(monthYear[1]))
                });
            }

            return result;
        }
    }
}
