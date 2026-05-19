namespace Contract.SignServices
{
    public interface IByteSigner
    {
        byte[] Sign(byte[] input);
    }
}
