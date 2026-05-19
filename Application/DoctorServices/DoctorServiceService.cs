using Contract.DoctorServices;
using Domain.DoctorServices;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.DoctorInfos;
using SqlServ4r.Repository.DoctorServices;
using SqlServ4r.Repository.DoctorSpecialties;
using Volo.Abp.DependencyInjection;

namespace Application.DoctorServices
{
    public class DoctorServiceService : ServiceBase, IDoctorServiceService, ITransientDependency
	{
		private readonly DoctorServiceRepository _doctorServiceRepository;
        private readonly DoctorSpecialtyRepository _doctorSpecialtyRepository;
        private readonly DoctorInfoRepository _doctorInfoRepository;

        public DoctorServiceService(DoctorServiceRepository doctorServiceRepository, DoctorSpecialtyRepository doctorSpecialtyRepository, DoctorInfoRepository doctorInfoRepository)
		{
			_doctorServiceRepository = doctorServiceRepository ?? throw new ArgumentNullException(nameof(doctorServiceRepository));
            _doctorSpecialtyRepository = doctorSpecialtyRepository ?? throw new ArgumentNullException(nameof(doctorSpecialtyRepository));
            _doctorInfoRepository = doctorInfoRepository ?? throw new ArgumentNullException(nameof(doctorInfoRepository));
        }

		public async Task<List<DoctorServiceDto>> GetListAsync()
		{
			var doctorServices = await _doctorServiceRepository.GetQueryable().Include(x => x.Doctor).Include(x => x.Service).ToListAsync();
			return ObjectMapper.Map<List<DoctorService>, List<DoctorServiceDto>>(doctorServices);
		}

		public async Task<List<DoctorServiceDto>> GetListByDoctorIdAsync(Guid doctorId)
		{
			var doctorServices = await _doctorServiceRepository.GetQueryable().Where(x => x.DoctorId == doctorId).Include(x => x.Doctor).Include(x => x.Service).ToListAsync();
			return ObjectMapper.Map<List<DoctorService>, List<DoctorServiceDto>>(doctorServices);
		}

		public async Task<List<DoctorServiceDto>> GetListByServiceIdAsync(Guid serviceId)
		{
			var doctorServices = await _doctorServiceRepository.GetQueryable().Where(x => x.ServiceId == serviceId).Include(x => x.Doctor).Include(x => x.Service).ToListAsync();
			var result = ObjectMapper.Map<List<DoctorService>, List<DoctorServiceDto>>(doctorServices);

			var doctorIds = result.Select(x => x.DoctorId).ToList();
			var doctorSpecialties = await _doctorSpecialtyRepository.GetQueryable().Where(x => doctorIds.Any(p => p == x.DoctorId)).Include(x => x.Specialty).ToListAsync();
			var doctorInfos = await _doctorInfoRepository.GetQueryable().Where(x => doctorIds.Any(p => p == x.DoctorId)).Include(x => x.ImageFile).ToListAsync();

            return result.Select(x => {
                x.Specialties = string.Join(", ", doctorSpecialties.Where(s => s.DoctorId == x.DoctorId).Select(x => x.Specialty.Name).Distinct());
				x.DoctorAvatarUrl = doctorInfos.FirstOrDefault(s => s.DoctorId == x.DoctorId)?.ImageFile?.URL;
                return x;
			}).ToList();

        }
	}
}
