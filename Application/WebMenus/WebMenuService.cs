using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Contract.WebMenus;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.WebMenus;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.WebMenus;
using Volo.Abp.DependencyInjection;

namespace Application.WebMenus
{
    public class WebMenuService : ServiceBase, IWebMenuService, ITransientDependency
    {
        private readonly WebMenuRepository _webMenuRepository;

        public WebMenuService(WebMenuRepository webMenuRepository)
        {
            _webMenuRepository = webMenuRepository;
        }

        public async Task<WebMenuDto> CreateAsync(CreateUpdateWebMenuDto input)
        {
            var webMenu = ObjectMapper.Map<CreateUpdateWebMenuDto, WebMenu>(input);
            await _webMenuRepository.AddAsync(webMenu);

            return ObjectMapper.Map<WebMenu, WebMenuDto>(webMenu);
        }

        public async Task<WebMenuDto> UpdateAsync(CreateUpdateWebMenuDto input, Guid id)
        {
            var item = await _webMenuRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var webMenu = ObjectMapper.Map(input, item);
            await _webMenuRepository.UpdateAsync(webMenu);

            return ObjectMapper.Map<WebMenu, WebMenuDto>(webMenu);
        }

        public async Task DeleteAsync(Guid id)
        {
            var webMenu = await _webMenuRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (webMenu is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var webMenus = await _webMenuRepository.GetListAsync(x => x.ParentMenuId == id);

            foreach (var item in webMenus)
            {
                item.ParentMenuId = null;
            }

            _webMenuRepository.UpdateRange(webMenus);

            _webMenuRepository.Remove(webMenu);
        }

        public async Task<List<WebMenuDto>> GetListAsync()
        {
            var webMenus = await _webMenuRepository
                .GetQueryable()
                .Include(x => x.Image)
                .Where(x => x.IsVisibled)
                .OrderBy(x => x.ODX)
                .ToListAsync();
            return ObjectMapper.Map<List<WebMenu>, List<WebMenuDto>>(webMenus);
        }

        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}
