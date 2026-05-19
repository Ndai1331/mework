using Contract.Provinces;
using Contract.ProvinceServices;
using Core.Const;
using Core.Exceptions;
using Domain.Provinces;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Provinces;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Provinces
{
    public class ProvinceService : ServiceBase,IProvinceService,ITransientDependency
    {
       private readonly ProvinceRepository _provinceRepository;


        public ProvinceService(ProvinceRepository provinceRepository)
        {
            _provinceRepository = provinceRepository;
        }


        public async Task<ProvinceDto> CreateAsync(CreateUpdateProvinceDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var province = ObjectMapper.Map<CreateUpdateProvinceDto, Province>(input);
            await _provinceRepository.AddAsync(province);
            
            return ObjectMapper.Map<Province,ProvinceDto>(province);
        }

      
        public async Task<ProvinceDto> UpdateAsync(CreateUpdateProvinceDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _provinceRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var province = ObjectMapper.Map(input,item);
            await _provinceRepository.UpdateAsync(province);
            return ObjectMapper.Map<Province,ProvinceDto>(province);
        }


        public async Task<ProvinceDto> GetByIdAsync(Guid id)
        {
            Province pro = await _provinceRepository.GetQueryable().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return ObjectMapper.Map<Province, ProvinceDto>(pro);
        }

        public async Task DeleteAsync(Guid id)
        {
            var province = await _provinceRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (province is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
           _provinceRepository.Remove(province);
        }

        public async Task<List<ProvinceDto>> GetListAsync()
        {
            var provinces = await _provinceRepository.GetQueryable().
                OrderBy(x=>x.ODX).ToListAsync();
            return ObjectMapper.Map<List<Province>, List<ProvinceDto>>(provinces);
        }
        
        public async Task<List<ProvinceDto>> GetListAsync(ProvinceFilterPagingDto filter)
        {
            var query = _provinceRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => (!string.IsNullOrEmpty(filter.CountryCode) ? !string.IsNullOrEmpty(x.CountryCode) && x.CountryCode.Equals(filter.CountryCode) : true)
                && (!string.IsNullOrEmpty(filter.FilterText) ? x.Name.Contains(filter.FilterText) : true));

            if (filter.Take > 0)
                query = query.OrderBy(x => x.ODX).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.ODX);

            List<Province> provinces = await query.ToListAsync();
            return ObjectMapper.Map<List<Province>, List<ProvinceDto>>(provinces);
        }
        
        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}