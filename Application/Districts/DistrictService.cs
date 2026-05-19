using Contract.Districts;
using Core.Const;
using Core.Exceptions;
using Domain.Districts;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Districts;
using SqlServ4r.Repository.Provinces;
using SqlServ4r.Repository.Users;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Districts
{
    public class DistrictService : ServiceBase, IDistrictService, ITransientDependency
    {
        private readonly DistrictRepository _districtRepository;
        private readonly ProvinceRepository _provinceRepository;
        private readonly UserRepository _userRepository;


        public DistrictService(
            DistrictRepository districtRepository,
            ProvinceRepository provinceRepository,
            UserRepository _userRepository)
        {
            _districtRepository = districtRepository;
            _provinceRepository = provinceRepository;
            _userRepository = _userRepository;
        }

        public async Task<DistrictDto> CreateAsync(CreateUpdateDistrictDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var district = ObjectMapper.Map<CreateUpdateDistrictDto, District>(input);
            district.Province = await _provinceRepository.FirstOrDefaultAsync(x => x.Id == input.ProvinceId);
            if (input.CreatedBy != null && input.CreatedBy != Guid.Empty)
            {
                district.User = await _userRepository.FirstOrDefaultAsync(x => x.Id == input.CreatedBy);
            }
            await _districtRepository.AddAsync(district);
            return ObjectMapper.Map<District, DistrictDto>(district);
        }

        public async Task<DistrictDto> UpdateAsync(CreateUpdateDistrictDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _districtRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var district = ObjectMapper.Map(input, item);
            district.Province = await _provinceRepository.FirstOrDefaultAsync(x => x.Id == input.ProvinceId);

            await _districtRepository.UpdateAsync(district);
            return ObjectMapper.Map<District, DistrictDto>(district);
        }



        public async Task DeleteAsync(Guid id)
        {
            var district = await _districtRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (district is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _districtRepository.Remove(district);

        }

        public async Task<List<DistrictDto>> GetListAsync(Guid? provinceId)
        {
            List<District> districts = new List<District>();
            if (provinceId == null || provinceId == Guid.Empty)
            {
                districts = await _districtRepository.GetQueryable().Include(x => x.Province).
                OrderBy(x => x.ODX).AsNoTracking().ToListAsync();
            }
            else
            {
                districts = await _districtRepository.GetQueryable()
                    .Include(x => x.Province).
                    Where(x => x.ProvinceId == provinceId).
                OrderBy(x => x.ODX).AsNoTracking().ToListAsync();
            }
            return ObjectMapper.Map<List<District>, List<DistrictDto>>(districts);
        }


        public async Task<DistrictDto> GetByIdAsync(Guid districtId)
        {
            District district = new District();
            district = await _districtRepository.GetQueryable().AsNoTracking().FirstOrDefaultAsync(x=> x.Id == districtId);
            return ObjectMapper.Map<District, DistrictDto>(district);
        }

        public async Task<List<DistrictDto>> GetListAsync(DistrictFilterPagingDto filter)
        {
            var query = _districtRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(x => x.Province)
                .Where(x =>
                    (filter.ProvinceId != null && filter.ProvinceId != Guid.Empty ? x.ProvinceId == filter.ProvinceId : true)
                    && (!string.IsNullOrEmpty(filter.CountryCode) ? x.Province != null && x.Province.CountryCode == filter.CountryCode : true)
                    && x.Name.Contains(filter.FilterText)
                );

            if (filter.Take > 0)
                query = query.OrderBy(x => x.ODX).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.ODX);

            List<District> districts = await query.ToListAsync();
            return ObjectMapper.Map<List<District>, List<DistrictDto>>(districts);
        }

        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}