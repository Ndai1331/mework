using Contract.VNPays;
using Domain.VNPays;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.VNPays;
using Volo.Abp.DependencyInjection;

namespace Application.VNPays
{
    public class VNPayService : ServiceBase, IVNPayService, ITransientDependency
    {
        private readonly VNPayLogRepository _vNPayLogRepository;
        private readonly UserRepository _userRepository;

        public VNPayService(VNPayLogRepository vNPayLogRepository, UserRepository userRepository)
        {
            _vNPayLogRepository = vNPayLogRepository ?? throw new ArgumentNullException(nameof(vNPayLogRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<VNPayLogDto> CreateAsync(CreateUpdateVNPayLogDto input)
        {
            var vnPayLog = ObjectMapper.Map<CreateUpdateVNPayLogDto, VNPayLog>(input);
            vnPayLog.Patient = await _userRepository.FirstOrDefaultAsync(x => x.Id == input.PatientId);

            await _vNPayLogRepository.AddAsync(vnPayLog);
            return ObjectMapper.Map<VNPayLog, VNPayLogDto>(vnPayLog);
        }
    }
}
