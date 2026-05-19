using Contract.BMIs;
using Contract.BMIServices;
using Core.Const;
using Core.Exceptions;
using Domain.BMIs;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BMIs;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.BMIs
{
    public class BMIService : ServiceBase,IBMIService,ITransientDependency
    {
       private readonly BMIRepository _bmiRepository;


        public BMIService(BMIRepository bmiRepository)
        {
            _bmiRepository = bmiRepository;
        }


        public async Task<BMIDto> CreateAsync(CreateUpdateBMIDto input)
        {
            var bmi = ObjectMapper.Map<CreateUpdateBMIDto, BMI>(input);
            await _bmiRepository.AddAsync(bmi);
            
            return ObjectMapper.Map<BMI,BMIDto>(bmi);
        }

      
        public async Task<BMIDto> UpdateAsync(CreateUpdateBMIDto input, Guid id)
        {
            var item = await _bmiRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var bmi = ObjectMapper.Map(input,item);
            await _bmiRepository.UpdateAsync(bmi);
            return ObjectMapper.Map<BMI,BMIDto>(bmi);
        }

        public async Task DeleteAsync(Guid id)
        {
            var bmi = await _bmiRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (bmi is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            bmi.IsDeleted = true;
            await _bmiRepository.UpdateAsync(bmi);

        }

        public async Task<List<BMIDto>> GetListAsync(Expression<Func<BMI, bool>>? expression = null)
        {
            List<BMI> bmis = new List<BMI>();

			if (expression == null)
            {
				bmis = await _bmiRepository.GetQueryable().OrderBy(x => x.ODX).ToListAsync();
			}
            else
            {
				bmis = await _bmiRepository.GetQueryable().Where(expression).
				OrderBy(x => x.ODX).ToListAsync();
			}

            return ObjectMapper.Map<List<BMI>, List<BMIDto>>(bmis);
        }
    }
}