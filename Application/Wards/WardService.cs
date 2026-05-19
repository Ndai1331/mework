using Contract.Wards;
using Core.Const;
using Core.Exceptions;
using Domain.Wards;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Districts;
using SqlServ4r.Repository.Provinces;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.Wards;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Wards
{
    public class WardService : ServiceBase,IWardService,ITransientDependency
    {
       private readonly WardRepository _wardRepository;
       private readonly DistrictRepository _districtRepository;
       private readonly ProvinceRepository _provinceRepository;
       private readonly UserRepository _userRepository;


        public WardService(
            WardRepository wardRepository,
            DistrictRepository districtRepository,
            ProvinceRepository provinceRepository,
            UserRepository _userRepository)
        {
            _wardRepository = wardRepository;
            _districtRepository = districtRepository;
            _provinceRepository = provinceRepository;
            _userRepository = _userRepository;
        }

        public async Task<WardDto> CreateAsync(CreateUpdateWardDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var ward = ObjectMapper.Map<CreateUpdateWardDto, Ward>(input);
            ward.District = await _districtRepository.FirstOrDefaultAsync(x => x.Id == input.DistrictId);

            await _wardRepository.AddAsync(ward);
            return ObjectMapper.Map<Ward,WardDto>(ward);
        }
        public async Task<WardDto> GetByIdAsync(Guid id)
        {
            Ward ward = await _wardRepository.GetQueryable().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return ObjectMapper.Map<Ward, WardDto>(ward);
        }

        public async Task<WardDto> UpdateAsync(CreateUpdateWardDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _wardRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var ward = ObjectMapper.Map(input,item);
            await _wardRepository.UpdateAsync(ward);
            return ObjectMapper.Map<Ward,WardDto>(ward);
        }

 

        public async Task DeleteAsync(Guid id)
        {
            var ward = await _wardRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (ward is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
           _wardRepository.Remove(ward);
           
        }

        public async Task<List<WardDto>> GetListAsync()
        {
            var wards = await (from ward in _wardRepository.GetQueryable()
                        join district in _districtRepository.GetQueryable()
                          on ward.DistrictId equals district.Id
                        join province in _provinceRepository.GetQueryable()
                          on district.ProvinceId equals province.Id
                        select new WardDto
                        {
                            Id = ward.Id,
                            Code = ward.Code,
                            Name = ward.Name,
                            ODX = ward.ODX,
                            DistrictId = district.Id,
                            DistrictName = district.Name,
                            ProvinceId = province.Id,
                            ProvinceName = province.Name,   
                        }).OrderBy(x => x.ODX).AsNoTracking().ToListAsync();

            return wards;// ObjectMapper.Map<List<Ward>, List<WardDto>>(wards);
        }

        public async Task<List<WardDto>> GetListAsync(WardFilterPagingDto filter)
        {
            var query = from ward in _wardRepository.GetQueryable().AsNoTracking()
                        join district in _districtRepository.GetQueryable().AsNoTracking()
                        on ward.DistrictId equals district.Id
                        join province in _provinceRepository.GetQueryable().AsNoTracking()
                        on district.ProvinceId equals province.Id
                        where (filter.DistrictId != null && filter.DistrictId != Guid.Empty ? ward.DistrictId == filter.DistrictId : true)
                            && (filter.ProvinceId != null && filter.ProvinceId != Guid.Empty ? district.ProvinceId == filter.ProvinceId : true)
                            && (!string.IsNullOrEmpty(filter.CountryCode) ? province != null && province.CountryCode == filter.CountryCode : true)
                            && (!string.IsNullOrEmpty(filter.FilterText) ? ward.Name.Contains(filter.FilterText) : true)
                        select new WardDto
                            {
                                Id = ward.Id,
                                Code = ward.Code,
                                Name = ward.Name,
                                ODX = ward.ODX,
                                DistrictId = district.Id,
                                DistrictName = district.Name,
                                ProvinceId = province.Id,
                                ProvinceName = province.Name,
                            };

            if (filter.Take > 0)
                query = query.OrderBy(x => x.ODX).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.ODX);

            var wards = await query.ToListAsync();

            return wards;
        }

        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}