using Contract.Signs.SignTemplates;
using Core.Const;
using Core.Exceptions;
using Core.Helper;
using Domain.Signs.SignTemplates;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignTemplates;
using SqlServ4r.Repository.UserDepartments;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignTemplates
{
    public class SignTemplateService : ServiceBase, ISignTemplateService, ITransientDependency
    {
        private readonly SignTemplateRepository _signTemplateRepository;
        private readonly SignTemplateDepartmentRepository _signTemplateDepartmentRepository;
        private readonly SignTemplateSignerRepository _signTemplateSignerRepository;
        private readonly UserDepartmentRepository _userDepartmentRepository;

        public SignTemplateService(SignTemplateRepository signTemplateRepository,
                                   SignTemplateDepartmentRepository signTemplateDepartmentRepository,
                                   SignTemplateSignerRepository signTemplateSignerRepository,
                                   UserDepartmentRepository userDepartmentRepository)
        {
            _signTemplateRepository = signTemplateRepository ?? throw new ArgumentNullException(nameof(signTemplateRepository));
            _signTemplateDepartmentRepository = signTemplateDepartmentRepository ?? throw new ArgumentNullException(nameof(signTemplateDepartmentRepository));
            _signTemplateSignerRepository = signTemplateSignerRepository ?? throw new ArgumentNullException(nameof(signTemplateSignerRepository));
            _userDepartmentRepository = userDepartmentRepository ?? throw new ArgumentNullException(nameof(userDepartmentRepository));
        }

        public async Task<SignTemplateDto> CreateAsync(CreateUpdateSignTemplateDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var entity = ObjectMapper.Map<SignTemplate>(input);

            await _signTemplateRepository.InsertAsync(entity);

            if (input.Signers != null && input.Signers.Any())
            {
                input.Signers = input.Signers.Select(x =>
                {
                    x.SignTemplateId = entity.Id;
                    return x;
                }).ToList();

                var signers = ObjectMapper.Map<List<SignTemplateSigner>>(input.Signers);
                await _signTemplateSignerRepository.AddRangeAsync(signers);
            }
            if (input.Departments != null && input.Departments.Any())
            {
                input.Departments = input.Departments.Select(x =>
                {
                    x.SignTemplateId = entity.Id;
                    return x;
                }).ToList();

                var departments = ObjectMapper.Map<List<SignTemplateDepartment>>(input.Departments);
                await _signTemplateDepartmentRepository.AddRangeAsync(departments);
            }

            return ObjectMapper.Map<SignTemplate, SignTemplateDto>(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var specialty = await _signTemplateRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (specialty is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            specialty.IsDeleted = true;
            await _signTemplateRepository.UpdateAsync(specialty);
        }

        public async Task<List<SignTemplateDto>> GetAllAsync(SignTemplateFilter? filter)
        {
            var entities = _signTemplateRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.SignGroup)
                .Include(c => c.Departments)
                .ThenInclude(c => c.Department)
                .Where(x => !x.IsDeleted && x.SignGroup != null && !x.SignGroup.IsDeleted);

            if (filter != null)
            {
                if (filter.DepartmentByUserId.HasValue && filter.DepartmentByUserId != Guid.Empty)
                {
                    var userDepartmentIds = await _userDepartmentRepository
                        .GetQueryable()
                        .AsNoTracking()
                        .Where(x => x.UserId == filter.DepartmentByUserId)
                        .Select(x => x.DepartmentId)
                        .ToListAsync();

                    if (userDepartmentIds != null)
                        entities = entities.Where(x => x.Departments.Any(c => userDepartmentIds.Any(s => s == c.DepartmentId)));
                }

                if (!string.IsNullOrEmpty(filter.Text))
                {
                    entities = entities.Where(x => x.Name.Contains(filter.Text));
                }

                entities = entities.OrderByDescending(x => x.CreatedDate);
                if (filter.Take > 0)
                    entities = entities.Skip(filter.Skip).Take(filter.Take);
            }
            else
                entities = entities.OrderByDescending(x => x.CreatedDate);

            var result = await entities.ToListAsync();

            return ObjectMapper.Map<List<SignTemplate>, List<SignTemplateDto>>(result);
        }

        public async Task<SignTemplateDto> GetByIdAsync(int id)
        {
            var entity = await _signTemplateRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.SignGroup)
                .Include(c => c.Signers)
                .ThenInclude(c => c.User)
                .Include(c => c.Departments)
                .ThenInclude(c => c.Department)
                .Include(c => c.SignGroup)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            return ObjectMapper.Map<SignTemplate, SignTemplateDto>(entity);
        }

        public async Task<SignTemplateDto> UpdateAsync(CreateUpdateSignTemplateDto input, int id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var oldEntity = await _signTemplateRepository.GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (oldEntity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var oldSigners = await _signTemplateSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.SignTemplateId == id)
                .ToListAsync();
            var oldDepartments = await _signTemplateDepartmentRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.SignTemplateId == id)
                .ToListAsync();

            string? oldFilePath = oldEntity.AbsolutePath;

            var entity = ObjectMapper.Map(input, oldEntity);
            entity.CreatedDate = oldEntity.CreatedDate;
            entity.CreatedBy = oldEntity.CreatedBy;
            entity.ModifiedDate = DateTime.Now;

            await _signTemplateRepository.UpdateAsync(entity);

            List<SignTemplateSigner> removeSigners;
            List<SignTemplateSigner> addSigners = new List<SignTemplateSigner>();
            List<SignTemplateSigner> updateSigners = new List<SignTemplateSigner>();
            if (input.Signers == null || !input.Signers.Any())
                removeSigners = oldSigners != null ? oldSigners : new List<SignTemplateSigner>();
            else
            {
                input.Signers = input.Signers.Select(x =>
                {
                    x.SignTemplateId = id;
                    return x;
                }).ToList();

                removeSigners = oldSigners != null ? oldSigners.Where(x => !input.Signers.Any(s => s.Id == x.Id)).ToList() : new List<SignTemplateSigner>();
                addSigners = ObjectMapper.Map<List<SignTemplateSigner>>(input.Signers.Where(x => x.Id == 0));
                updateSigners = ObjectMapper.Map<List<SignTemplateSigner>>(input.Signers.Where(x => x.Id > 0));
            }

            if (removeSigners.Any())
            {
                _signTemplateSignerRepository.RemoveRange(removeSigners);
            }
            if (updateSigners.Any())
            {
                _signTemplateSignerRepository.UpdateRange(updateSigners);
            }
            if (addSigners.Any())
            {
                await _signTemplateSignerRepository.AddRangeAsync(addSigners);
            }

            List<SignTemplateDepartment> removeDepartments;
            List<SignTemplateDepartment> addDepartments = new List<SignTemplateDepartment>();
            if (input.Departments == null || !input.Departments.Any())
                removeDepartments = oldDepartments != null ? oldDepartments : new List<SignTemplateDepartment>();
            else
            {
                input.Departments = input.Departments.Select(x =>
                {
                    x.SignTemplateId = id;
                    return x;
                }).ToList();

                removeDepartments = oldDepartments != null ? oldDepartments.Where(x => !input.Departments.Any(s => s.Id == x.Id)).ToList() : new List<SignTemplateDepartment>();
                addDepartments = ObjectMapper.Map<List<SignTemplateDepartment>>(input.Departments.Where(x => x.Id == 0));
            }

            if (removeDepartments.Any())
            {
                _signTemplateDepartmentRepository.RemoveRange(removeDepartments);
            }
            if (addDepartments.Any())
            {
                await _signTemplateDepartmentRepository.AddRangeAsync(addDepartments);
            }

            if (!string.IsNullOrEmpty(oldFilePath) && !oldFilePath.Equals(entity.AbsolutePath))
            {
                FileHelper.RemoveFileAsync(oldFilePath);
            }
            return ObjectMapper.Map<SignTemplate, SignTemplateDto>(entity);
        }

        private static (string Name, string Code) TrimText(string name, string code)
        {
            return (name.Trim(), code.Trim().ToUpper());
        }

    }
}
