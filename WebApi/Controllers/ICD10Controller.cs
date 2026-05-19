using Application.ICD10s;
using Contract;
using Contract.ICD10s;
using Contract.ICD10Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/ICD10s/")]
    [Authorize]
    public class ICD10Controller : IICD10Service
    {
        private ICD10Service _icd10Service;
        public ICD10Controller(ICD10Service icd10Service)
        {
            _icd10Service = icd10Service;
        }
        
        [HttpPost]
        public async Task<ICD10Dto> CreateAsync(CreateUpdateICD10Dto input)
        {
            return await _icd10Service.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ICD10Dto> UpdateAsync(CreateUpdateICD10Dto input, Guid id)
        {
            return  await _icd10Service.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _icd10Service.DeleteAsync(id);
        }

        //[HttpGet]
        //public async Task<List<ICD10Dto>> GetListAsync(BaseFilterPagingDto filter)
        //{
        //    return await _icd10Service.GetListAsync(filter);
        //}

        [HttpPost]
        [Route("search")]
        public async Task<ApiResponseBase<ICD10SearchResponseDto>> GetListAsync(BaseFilterPagingDto filter)
        {
            return await _icd10Service.GetListAsync(filter);
        }
    }
}