using Contract;
using Contract.Departments;
using Contract.DoctorInfos;
using Contract.DoctorWorkHours;
using Contract.Identity.UserManager;
using Contract.Positions;
using Contract.Services;
using Contract.Specialties;
using Contract.UserReviews;
using Core.Const;
using Core.Extension;
using Core.Exceptions;
using Domain.DoctorInfos;
using Domain.DoctorServices;
using Domain.DoctorSpecialties;
using Domain.DoctorWorkHours;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.DoctorInfos;
using SqlServ4r.Repository.DoctorServices;
using SqlServ4r.Repository.DoctorSpecialties;
using SqlServ4r.Repository.DoctorWorkHours;
using SqlServ4r.Repository.Files;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.DoctorInfos
{
    public class DoctorInfoService : ServiceBase, IDoctorInfoService, ITransientDependency
    {
        private readonly DoctorInfoRepository _doctorInfoRepository;
        private readonly DoctorSpecialtyRepository _doctorSpecialtyRepository;
        private readonly DoctorServiceRepository _doctorServiceRepository;
        private readonly DoctorWorkHourRepository _doctorWorkHourRepository;
        private readonly StaticFileRepository _fileRepository;
        public DoctorInfoService(DoctorInfoRepository doctorInfoRepository,
            DoctorSpecialtyRepository doctorSpecialtyRepository,
            DoctorServiceRepository doctorServiceRepository,
            DoctorWorkHourRepository doctorWorkHourRepository,
            StaticFileRepository fileRepository)
        {
            _doctorInfoRepository = doctorInfoRepository;
            _doctorSpecialtyRepository = doctorSpecialtyRepository;
            _doctorServiceRepository = doctorServiceRepository;
            this._doctorWorkHourRepository = doctorWorkHourRepository;
            this._fileRepository = fileRepository;
        }

        public async Task<List<DoctorInfoDto>> GetListAsync(DoctorInfoFilterPagingDto? paging = null)
        {
            var doctorInfos = await _doctorInfoRepository.GetListByRoles(paging);

            return ObjectMapper.Map<List<DoctorInfo>, List<DoctorInfoDto>>(doctorInfos);
        }

        public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigationProperties(DoctorInfoFilterPagingDto? paging = null)
        {
            var doctorInfos = await _doctorInfoRepository.GetListWithNavigationProperties(paging);

            var doctors= doctorInfos.Select(x => new DoctorInfoWithNavigationDto()
            {
                User = ObjectMapper.Map<UserDto>(x.User),
                DoctorInfo = x.DoctorInfo != null ? new DoctorInfoDto(){
                    Id = x.DoctorInfo.Id,
                    DoctorId = x.DoctorInfo.DoctorId,
                    Skills = x.DoctorInfo.Skills,
                    Profile = x.DoctorInfo.Profile,
                    Biography = x.DoctorInfo.Biography,
                    ODX = x.DoctorInfo.ODX,
                    IsVisibled = x.DoctorInfo.IsVisibled,
                    ImageId = x.DoctorInfo.ImageId,
                    ImageUrl = x.DoctorInfo.ImageFile?.URL,
                    DoctorName = x.DoctorInfo.Doctor != null ? x.DoctorInfo.Doctor.FirstName + " " + x.DoctorInfo.Doctor.LastName : string.Empty,
                    Slug = x.DoctorInfo.Doctor != null ? (x.DoctorInfo.Doctor.FirstName + " " + x.DoctorInfo.Doctor.LastName).GenerateSlug() : string.Empty,
                } : new DoctorInfoDto(),
                SpecialtyIds = x.DoctorSpecialties.Select(s => s.SpecialtyId).ToList(),
                ServiceIds = x.DoctorServices.Select(s => s.ServiceId).ToList(),
                Departments = ObjectMapper.Map<List<DepartmentDto>>(x.Departments),
                Position = ObjectMapper.Map<PositionDto>(x.Position),
                TotalReview = x.UserReviews != null ? x.UserReviews.Count : 0,
                ReviewRate = x.UserReviews != null ? Math.Round(x.UserReviews.Sum(x => (float)x.LevelSatisfaction) / (x.UserReviews.Count() > 0 ? x.UserReviews.Count() : 1), 1) : 0
            }).ToList();

            return doctors;
        }

        public async Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigation2Properties(DoctorInfoFilterPagingDto? paging = null)
        {
            var doctorInfos = await _doctorInfoRepository.GetListWithNavigation2Properties(paging);

            return doctorInfos.Select(x => new DoctorInfoWithNavigationDto()
            {
                User = ObjectMapper.Map<UserDto>(x.DoctorInfo.Doctor),
                DoctorInfo = x.DoctorInfo != null ? new DoctorInfoDto(){
                    Id = x.DoctorInfo.Id,
                    DoctorId = x.DoctorInfo.DoctorId,
                    Skills = x.DoctorInfo.Skills,
                    Profile = x.DoctorInfo.Profile,
                    Biography = x.DoctorInfo.Biography,
                    ODX = x.DoctorInfo.ODX,
                    IsVisibled = x.DoctorInfo.IsVisibled,
                    ImageId = x.DoctorInfo.ImageId,
                    ImageUrl = x.DoctorInfo.ImageFile?.URL,
                    DoctorName = x.DoctorInfo.Doctor != null ? x.DoctorInfo.Doctor.FirstName + " " + x.DoctorInfo.Doctor.LastName : string.Empty,
                    Slug = x.DoctorInfo.Doctor != null ? (x.DoctorInfo.Doctor.FirstName + " " + x.DoctorInfo.Doctor.LastName).GenerateSlug() : string.Empty,
                } : new DoctorInfoDto(),
                SpecialtyIds = x.DoctorSpecialties.Select(s => s.SpecialtyId).ToList(),
                Specialties = ObjectMapper.Map<List<SpecialtyDto>>(x.DoctorSpecialties.Select(s => s.Specialty)),
                ServiceIds = x.DoctorServices != null ? x.DoctorServices.Select(s => s.ServiceId).ToList() : new List<Guid>(),
                Services = ObjectMapper.Map<List<ServiceDto>>(x.DoctorServices?.Select(s => s.Service)),
                AppointmentCount = x.AppointmentCount,
                // UserReviews = ObjectMapper.Map<List<UserReviewDto>>(x.UserReviews),
                TotalReview = x.UserReviews != null ? x.UserReviews.Count() : 0,
                ReviewRate = x.UserReviews != null ? Math.Round(x.UserReviews.Sum(x => (float)x.LevelSatisfaction) / (x.UserReviews.Count() > 0 ? x.UserReviews.Count() : 1), 1) : 0
            }).ToList();
        }
        
        public async Task<DoctorSearchResultDto> GetListWithNavigation2PropertiesAndPaging(DoctorInfoFilterPagingDto? paging = null)
        {
            DoctorSearchResultDto result = new DoctorSearchResultDto();

            var doctorInfos = await _doctorInfoRepository.GetListWithNavigation2PropertiesAndPaging(paging);

            result.TotalItems = doctorInfos.TotalItems;
            result.Items = doctorInfos.Items.Select(x => new DoctorInfoWithNavigationDto()
            {
                User = ObjectMapper.Map<UserDto>(x.DoctorInfo.Doctor),
                DoctorInfo = x.DoctorInfo != null ? new DoctorInfoDto(){
                    Id = x.DoctorInfo.Id,
                    DoctorId = x.DoctorInfo.DoctorId,
                    Skills = x.DoctorInfo.Skills,
                    Profile = x.DoctorInfo.Profile,
                    Biography = x.DoctorInfo.Biography,
                    ODX = x.DoctorInfo.ODX,
                    IsVisibled = x.DoctorInfo.IsVisibled,
                    ImageId = x.DoctorInfo.ImageId,
                    ImageUrl = x.DoctorInfo.ImageFile?.URL,
                    DoctorName = x.DoctorInfo.Doctor != null ? x.DoctorInfo.Doctor.FirstName + " " + x.DoctorInfo.Doctor.LastName : string.Empty,
                    Slug = x.DoctorInfo.Doctor != null ? (x.DoctorInfo.Doctor.FirstName + " " + x.DoctorInfo.Doctor.LastName).GenerateSlug() : string.Empty,
                } : new DoctorInfoDto(),
                SpecialtyIds = x.DoctorSpecialties.Select(s => s.SpecialtyId).ToList(),
                Specialties = ObjectMapper.Map<List<SpecialtyDto>>(x.DoctorSpecialties.Select(s => s.Specialty)),
                ServiceIds = x.DoctorServices != null ? x.DoctorServices.Select(s => s.ServiceId).ToList() : new List<Guid>(),
                Services = ObjectMapper.Map<List<ServiceDto>>(x.DoctorServices?.Select(s => s.Service)),
                AppointmentCount = x.AppointmentCount,
                UserReviews = ObjectMapper.Map<List<UserReviewDto>>(x.UserReviews),
                ReviewRate = x.UserReviews != null ? x.UserReviews.Sum(x => (float)x.LevelSatisfaction) / (x.UserReviews.Count() > 0 ? x.UserReviews.Count() : 1) : 0
            }).ToList();

            return result;
        }

        public async Task<DoctorInfoDto> UpdateAsync(CreateUpdateDoctorInfoWithNavigationDto input, Guid id)
        {
            var doctorInfo = await _doctorInfoRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (doctorInfo is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var entity = ObjectMapper.Map(input.DoctorInfo, doctorInfo);

            if(entity.ImageId != null)
            {
                var image = await _fileRepository.FirstOrDefaultAsync(x => x.Id == entity.ImageId);
                if(image != null)
                {
                    entity.ImageFile = image;
                }
            }
            
            await _doctorInfoRepository.UpdateAsync(entity);

            var oldDoctorSpecialties = await _doctorSpecialtyRepository.GetQueryable().Where(x => x.DoctorId == entity.DoctorId).ToListAsync();
            if (oldDoctorSpecialties.Any())
                _doctorSpecialtyRepository.RemoveRange(oldDoctorSpecialties);

            if (input.SpecialtyIds.Any())
            {
                await _doctorSpecialtyRepository.AddRangeAsync(input.SpecialtyIds.Select(s => new DoctorSpecialty()
                {
                    Id = Guid.NewGuid(),
                    SpecialtyId = s,
                    DoctorId = entity.DoctorId,
                    CreatedBy = entity.CreatedBy,
                    ModifiedBy = entity.ModifiedBy
                }));
            }

            var oldDoctorServices = await _doctorServiceRepository.GetQueryable().Where(x => x.DoctorId == entity.DoctorId).ToListAsync();
            if (oldDoctorServices.Any())
                _doctorServiceRepository.RemoveRange(oldDoctorServices);

            if (input.ServiceIds.Any())
            {
                await _doctorServiceRepository.AddRangeAsync(input.ServiceIds.Select(s => new DoctorService()
                {
                    Id = Guid.NewGuid(),
                    ServiceId = s,
                    DoctorId = entity.DoctorId,
                    CreatedBy = entity.CreatedBy,
                    ModifiedBy = entity.ModifiedBy
                }));
            }

            var oldWorkHours = await _doctorWorkHourRepository.GetQueryable().Where(x => x.DoctorId == entity.DoctorId).ToListAsync();
            if (oldWorkHours.Any())
                _doctorWorkHourRepository.RemoveRange(oldWorkHours);

            if (input.DoctorWorkHours.Any())
            {
                await _doctorWorkHourRepository.AddRangeAsync(ObjectMapper.Map<List<CreateUpdateDoctorWorKHourDto>, List<DoctorWorkHour>>(input.DoctorWorkHours));
            }

            return ObjectMapper.Map<DoctorInfo, DoctorInfoDto>(entity);
        }



        public async Task<DoctorInfoDto> CreateAsync(CreateUpdateDoctorInfoWithNavigationDto input)
        {
            DoctorInfo doctorInfo = new DoctorInfo();
           
            var entity = ObjectMapper.Map(input.DoctorInfo, doctorInfo);
            await _doctorInfoRepository.AddAsync(entity);

            if (input.SpecialtyIds.Any())
            {
                await _doctorSpecialtyRepository.AddRangeAsync(input.SpecialtyIds.Select(s => new DoctorSpecialty()
                {
                    Id = Guid.NewGuid(),
                    SpecialtyId = s,
                    DoctorId = entity.DoctorId,
                    CreatedBy = entity.CreatedBy,
                    ModifiedBy = entity.ModifiedBy
                }));
            }

            if (input.ServiceIds.Any())
            {
                await _doctorServiceRepository.AddRangeAsync(input.ServiceIds.Select(s => new DoctorService()
                {
                    Id = Guid.NewGuid(),
                    ServiceId = s,
                    DoctorId = entity.DoctorId,
                    CreatedBy = entity.CreatedBy,
                    ModifiedBy = entity.ModifiedBy
                }));
            }
            if (input.DoctorWorkHours.Any())
            {
                await _doctorWorkHourRepository.AddRangeAsync(ObjectMapper.Map<List<CreateUpdateDoctorWorKHourDto>, List<DoctorWorkHour>>(input.DoctorWorkHours));
            }

            return ObjectMapper.Map<DoctorInfo, DoctorInfoDto>(entity);
        }

    }
}
