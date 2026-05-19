using Contract.BloodPressures;
using Contract.BloodPressureServices;
using Core.Const;
using Core.Exceptions;
using Domain.BloodPressures;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BloodPressures;
using SqlServ4r.Repository.GlycemicIndexs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.BloodPressures
{
	public class BloodPressureService : ServiceBase,IBloodPressureService,ITransientDependency
    {
       private readonly BloodPressureRepository _bloodPressureRepository;


        public BloodPressureService(BloodPressureRepository bmiRepository)
        {
            _bloodPressureRepository = bmiRepository;
        }


        public async Task<BloodPressureDto> CreateAsync(CreateUpdateBloodPressureDto input)
        {
            var bloodPressure = ObjectMapper.Map<CreateUpdateBloodPressureDto, BloodPressure>(input);
            await _bloodPressureRepository.AddAsync(bloodPressure);
            
            return ObjectMapper.Map<BloodPressure,BloodPressureDto>(bloodPressure);
        }

      
        public async Task<BloodPressureDto> UpdateAsync(CreateUpdateBloodPressureDto input, Guid id)
        {
            var item = await _bloodPressureRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var bloodPressure = ObjectMapper.Map(input,item);
            await _bloodPressureRepository.UpdateAsync(bloodPressure);
            return ObjectMapper.Map<BloodPressure,BloodPressureDto>(bloodPressure);
        }

        public async Task DeleteAsync(Guid id)
        {
            var bloodPressure = await _bloodPressureRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (bloodPressure is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            bloodPressure.IsDeleted = true;
            await _bloodPressureRepository.UpdateAsync(bloodPressure);
        }

        public async Task<List<BloodPressureDto>> GetListAsync(Expression<Func<BloodPressure, bool>>? expression = null)
        {
			List<BloodPressure> bloodPressure = new List<BloodPressure>();

			if (expression == null)
			{
				bloodPressure = await _bloodPressureRepository.GetQueryable().OrderBy(x => x.ODX).Where(x=>!x.IsDeleted).ToListAsync();
			}
			else
			{
				bloodPressure = await _bloodPressureRepository.GetQueryable().Where(x => !x.IsDeleted).Where(expression).
				OrderBy(x => x.ODX).ToListAsync();
			}

			return ObjectMapper.Map<List<BloodPressure>, List<BloodPressureDto>>(bloodPressure);
        }
    }
}