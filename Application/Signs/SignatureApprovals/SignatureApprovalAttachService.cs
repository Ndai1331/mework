using Contract.Signs.SignatureApprovals;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignatureApprovals
{
    public class SignatureApprovalAttachService : ServiceBase, ISignatureApprovalAttachService, ITransientDependency
    {
        private readonly SignatureApprovalAttachRepository _signatureApprovalAttachRepository;

        public SignatureApprovalAttachService(SignatureApprovalAttachRepository signatureApprovalAttachRepository)
        {
            _signatureApprovalAttachRepository = signatureApprovalAttachRepository ?? throw new ArgumentNullException(nameof(signatureApprovalAttachRepository));
        }

        public async Task<List<SignatureApprovalAttachDto>> GetListAsync(Guid approvalId)
        {
            var result = await _signatureApprovalAttachRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.Approval)
                .Where(x => x.ApprovalId == approvalId)
                .ToListAsync();
            return ObjectMapper.Map<List<SignatureApprovalAttachDto>>(result);
        }
    }
}
