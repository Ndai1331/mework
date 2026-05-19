using Contract.Signs.SignatureApprovals;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Signs.SignatureApprovals;
using Volo.Abp.DependencyInjection;

namespace Application.Signs.SignatureApprovals
{
    public class SignatureApprovalDepartmentService : ServiceBase, ISignatureApprovalDepartmentService, ITransientDependency
    {
        private readonly SignatureApprovalDepartmentRepository _signatureApprovalDepartmentRepository;

        public SignatureApprovalDepartmentService(SignatureApprovalDepartmentRepository signatureApprovalDepartmentRepository)
        {
            _signatureApprovalDepartmentRepository = signatureApprovalDepartmentRepository ?? throw new ArgumentNullException(nameof(signatureApprovalDepartmentRepository));
        }

        public async Task<List<SignatureApprovalDepartmentDto>> GetListAsync(Guid approvalId)
        {
            var result = await _signatureApprovalDepartmentRepository
                .GetQueryable()
                .AsNoTracking()
                .Include(c => c.Approval)
                .Include(c => c.Department)
                .Where(x => x.ApprovalId == approvalId)
                .ToListAsync();
            return ObjectMapper.Map<List<SignatureApprovalDepartmentDto>>(result);
        }
    }
}
