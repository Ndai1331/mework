using Contract.GlycemicIndexs;
using Contract.GlycemicIndexServices;
using Core.Const;
using Core.Exceptions;
using Domain.GlycemicIndexs;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BMIs;
using SqlServ4r.Repository.GlycemicIndexs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.GlycemicIndexs
{
	public class GlycemicIndexService : ServiceBase,IGlycemicIndexService,ITransientDependency
    {
       private readonly GlycemicIndexRepository _glycemicIndexRepository;


        public GlycemicIndexService(GlycemicIndexRepository glycemicIndexRepository)
        {
            _glycemicIndexRepository = glycemicIndexRepository;
        }


        public async Task<GlycemicIndexDto> CreateAsync(CreateUpdateGlycemicIndexDto input)
        {
            var glycemicIndex = ObjectMapper.Map<CreateUpdateGlycemicIndexDto, GlycemicIndex>(input);
            await _glycemicIndexRepository.AddAsync(glycemicIndex);
            
            return ObjectMapper.Map<GlycemicIndex,GlycemicIndexDto>(glycemicIndex);
        }

      
        public async Task<GlycemicIndexDto> UpdateAsync(CreateUpdateGlycemicIndexDto input, Guid id)
        {
            var item = await _glycemicIndexRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var glycemicIndex = ObjectMapper.Map(input,item);
            await _glycemicIndexRepository.UpdateAsync(glycemicIndex);
            return ObjectMapper.Map<GlycemicIndex,GlycemicIndexDto>(glycemicIndex);
        }

        public async Task DeleteAsync(Guid id)
        {
            var glycemicIndex = await _glycemicIndexRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (glycemicIndex is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            glycemicIndex.IsDeleted = true;
            await _glycemicIndexRepository.UpdateAsync(glycemicIndex);
        }

        public async Task<List<GlycemicIndexDto>> GetListAsync()
		{
			List<GlycemicIndex> glycemicIndexs = new List<GlycemicIndex>();

            glycemicIndexs = await _glycemicIndexRepository.GetQueryable().Where(x => !x.IsDeleted).
            OrderBy(x => x.ODX).ToListAsync();

            return ObjectMapper.Map<List<GlycemicIndex>, List<GlycemicIndexDto>>(glycemicIndexs);
        }
    }
}