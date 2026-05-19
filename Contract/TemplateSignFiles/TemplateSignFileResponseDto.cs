namespace Contract.TemplateSignFiles
{
    public class TemplateSignFileResponseDto
    {
        public int TotalItem { set; get; } = 0;
        public List<TemplateSignFileDto> Result { set; get; } = new List<TemplateSignFileDto>();
    }
}
