using Contract.Signs.SignatureApprovals;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignatureApprovals
{
    public class SignatureApprovalSignerService : ServiceBase, ISignatureApprovalSignerService, ITransientDependency
    {
        private readonly SignatureApprovalSignerRepository _signatureApprovalSignerRepository;

        public SignatureApprovalSignerService(SignatureApprovalSignerRepository signatureApprovalSignerRepository)
        {
            _signatureApprovalSignerRepository = signatureApprovalSignerRepository ?? throw new ArgumentNullException(nameof(signatureApprovalSignerRepository));
        }

        public async Task<List<SignatureApprovalSignerDto>> GetListAsync(Guid approvalId)
        {
            var result = await _signatureApprovalSignerRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.Approval)
                .Include(c => c.User)
                .Where(x => x.ApprovalId == approvalId)
                .OrderByDescending(c => c.CreatedDate)
                .ThenByDescending(c => c.Index)
                .ToListAsync();
            return ObjectMapper.Map<List<SignatureApprovalSignerDto>>(result);
        }
    }
}
