namespace Contract.VNPays
{
    public interface IVNPayService
    {
        Task<VNPayLogDto> CreateAsync(CreateUpdateVNPayLogDto input);
    }
}
