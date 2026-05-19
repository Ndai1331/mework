using Bnnsoft.Sdk;

namespace SignClass
{
    public class SignByte : Bnn.SignLib.IByteSigner
    {
        private VinHsmServiceClient signClient;

        public SignByte(VinHsmServiceClient signClient)
        {
            this.signClient = signClient;
        }

        public byte[] Sign(byte[] digestInfo)
        {
            return signClient.Sign(digestInfo);
        }
    }

}

