using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract;
using Contract.ICD10s;
using Contract.ICD10Services;
using WebClient.RequestHttp;

namespace WebClient.Service.ICD10s
{
    public class ICD10Service : IICD10Service
    {
        public ICD10Service()
        {
            
        }
        
        public async Task<ApiResponseBase<ICD10SearchResponseDto>> GetListAsync(BaseFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<ICD10SearchResponseDto>>("icd10s/search", filter);
            //return await RequestClient.GetAPIAsync<List<ICD10Dto>>("icd10s");
        }

        public async Task<ICD10Dto> CreateAsync(CreateUpdateICD10Dto input)
        {
            return await RequestClient.PostAPIAsync<ICD10Dto>("icd10s", input);

        }

        public async Task<ICD10Dto> UpdateAsync(CreateUpdateICD10Dto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ICD10Dto>($"icd10s/{id}" , input);
        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"icd10s/{id}");
        }
    }
}