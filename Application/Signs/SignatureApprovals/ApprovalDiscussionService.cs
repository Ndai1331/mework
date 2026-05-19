using Contract.Signs.SignatureApprovals;
using Core.Const;
using Core.Exceptions;
using Domain.Signs.SignatureApprovals;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignatureApprovals
{
    public class ApprovalDiscussionService : ServiceBase, IApprovalDiscussionService, ITransientDependency
    {
        private readonly ApprovalDiscussionRepository _approvalDiscussionRepository;

        public ApprovalDiscussionService(ApprovalDiscussionRepository approvalDiscussionRepository)
        {
            _approvalDiscussionRepository = approvalDiscussionRepository ?? throw new ArgumentNullException(nameof(approvalDiscussionRepository));
        }

        public async Task<ApprovalDiscussionDto> CreateAsync(CreateUpdateApprovalDiscussionDto input)
        {
            var entity = ObjectMapper.Map<ApprovalDiscussion>(input);

            await _approvalDiscussionRepository.InsertAsync(entity);

            return ObjectMapper.Map<ApprovalDiscussion, ApprovalDiscussionDto>(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _approvalDiscussionRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            entity.IsDelete = true;
            await _approvalDiscussionRepository.UpdateAsync(entity);
        }

        public async Task<List<ApprovalDiscussionDto>> GetListAsync(Guid approvalId)
        {
            var result = await _approvalDiscussionRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.Approval)
                .Include(c => c.User)
                .Where(x => x.ApprovalId == approvalId)
                .ToListAsync();
            return ObjectMapper.Map<List<ApprovalDiscussionDto>>(result);
        }

        public async Task<ApprovalDiscussionDto> UpdateAsync(CreateUpdateApprovalDiscussionDto input, Guid id)
        {
            var oldEntity = await _approvalDiscussionRepository.GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (oldEntity is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var entity = ObjectMapper.Map(input, oldEntity);
            entity.CommentDate = oldEntity.CommentDate;

            await _approvalDiscussionRepository.UpdateAsync(entity);

            return ObjectMapper.Map<ApprovalDiscussion, ApprovalDiscussionDto>(entity);
        }
    }
}
