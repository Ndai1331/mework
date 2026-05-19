using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Contract;
using Contract.AppHistories;
using Contract.ICD10s;
using Contract.ICD10Services;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.ICD10s;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.ICD10s;
using Volo.Abp.DependencyInjection;

namespace Application.ICD10s
{
    public class ICD10Service : ServiceBase,IICD10Service,ITransientDependency
    {
       private readonly ICD10Repository _icd10Repository;


        public ICD10Service(ICD10Repository icd10Repository)
        {
            _icd10Repository = icd10Repository;
        }


        public async Task<ICD10Dto> CreateAsync(CreateUpdateICD10Dto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var icd10 = ObjectMapper.Map<CreateUpdateICD10Dto, ICD10>(input);

            await _icd10Repository.AddAsync(icd10);
            
            return ObjectMapper.Map<ICD10,ICD10Dto>(icd10);
        }

      
        public async Task<ICD10Dto> UpdateAsync(CreateUpdateICD10Dto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _icd10Repository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var icd10 = ObjectMapper.Map(input,item);
            await _icd10Repository.UpdateAsync(icd10);
            return ObjectMapper.Map<ICD10,ICD10Dto>(icd10);
        }

        public async Task DeleteAsync(Guid id)
        {
            var icd10 = await _icd10Repository.FirstOrDefaultAsync(x => x.Id == id);

            if (icd10 is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
           _icd10Repository.Remove(icd10);
        }

        public async Task<ApiResponseBase<ICD10SearchResponseDto>> GetListAsync(BaseFilterPagingDto filter)
        {
            //var icd10s = await _icd10Repository.GetQueryable().
            //    OrderBy(x=>x.ODX).Skip(filter.Skip).Take(filter.Take).ToListAsync();
            //return ObjectMapper.Map<List<ICD10>, List<ICD10Dto>>(icd10s);

            ApiResponseBase<ICD10SearchResponseDto> result = new ApiResponseBase<ICD10SearchResponseDto>();
            try
            {
                result.Data = new ICD10SearchResponseDto();

                var icd10s = _icd10Repository
                    .GetQueryable()
                    .AsQueryable()
                    .Where(x =>
                      (!string.IsNullOrEmpty(filter.Code) ? x.Code.Contains(filter.Code.Trim()) : true)
                    && (!string.IsNullOrEmpty(filter.Name) ? x.Name.Contains(filter.Name.Trim()) : true));

                result.Data.TotalItem = icd10s.Count();

                if (filter.Take > 0)
                    icd10s = icd10s.OrderBy(x => x.ODX).Skip(filter.Skip).Take(filter.Take);

                result.Data.Result = ObjectMapper.Map<List<ICD10>, List<ICD10Dto>>(await icd10s.ToListAsync());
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
    }
}