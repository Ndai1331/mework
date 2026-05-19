using Contract.Signs.SignatureApprovals;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignatureApprovals
{
    public class SignatureApprovalReceiverService : ServiceBase, ISignatureApprovalReceiverService, ITransientDependency
    {
        private readonly SignatureApprovalReceiverRepository _signatureApprovalReceiverRepository;

        public SignatureApprovalReceiverService(SignatureApprovalReceiverRepository signatureApprovalReceiverRepository)
        {
            _signatureApprovalReceiverRepository = signatureApprovalReceiverRepository ?? throw new ArgumentNullException(nameof(signatureApprovalReceiverRepository));
        }

        public async Task<List<SignatureApprovalReceiverDto>> GetListAsync(Guid approvalId)
        {
            var result = await _signatureApprovalReceiverRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.Approval)
                .Include(c => c.User)
                .Where(x => x.ApprovalId == approvalId)
                .ToListAsync();
            return ObjectMapper.Map<List<SignatureApprovalReceiverDto>>(result);
        }
    }
}
