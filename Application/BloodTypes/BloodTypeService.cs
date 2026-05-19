using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Contract.BloodTypes;
using Contract.BloodTypeServices;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.BloodTypes;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BloodTypes;
using Volo.Abp.DependencyInjection;

namespace Application.BloodTypes
{
    public class BloodTypeService : ServiceBase,IBloodTypeService,ITransientDependency
    {
       private readonly BloodTypeRepository _bloodTypeRepository;


        public BloodTypeService(BloodTypeRepository bloodTypeRepository)
        {
            _bloodTypeRepository = bloodTypeRepository;
        }


        public async Task<BloodTypeDto> CreateAsync(CreateUpdateBloodTypeDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var bloodType = ObjectMapper.Map<CreateUpdateBloodTypeDto, BloodType>(input);
            await _bloodTypeRepository.AddAsync(bloodType);
            
            return ObjectMapper.Map<BloodType,BloodTypeDto>(bloodType);
        }

      
        public async Task<BloodTypeDto> UpdateAsync(CreateUpdateBloodTypeDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _bloodTypeRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var bloodType = ObjectMapper.Map(input,item);
            await _bloodTypeRepository.UpdateAsync(bloodType);
            return ObjectMapper.Map<BloodType,BloodTypeDto>(bloodType);
        }

        public async Task DeleteAsync(Guid id)
        {
            var bloodType = await _bloodTypeRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (bloodType is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
           _bloodTypeRepository.Remove(bloodType);
        }

        public async Task<List<BloodTypeDto>> GetListAsync()
        {
            var bloodTypes = await _bloodTypeRepository.GetQueryable().
                OrderBy(x=>x.ODX).ToListAsync();
            return ObjectMapper.Map<List<BloodType>, List<BloodTypeDto>>(bloodTypes);
        }
        
        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}