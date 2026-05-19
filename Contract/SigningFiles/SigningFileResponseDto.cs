using Contract.SigningFiles;

namespace Contract.SigningFiles
{
    public class SigningFileResponseDto
    {
        public int TotalItem { set; get; } = 0;
        public List<SigningFileDto> Result { set; get; } = new List<SigningFileDto>();
    }
}
