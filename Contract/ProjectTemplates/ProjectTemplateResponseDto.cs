namespace Contract.ProjectTemplates
{
    public class ProjectTemplateResponseDto
    {
        public int TotalItem { set; get; } = 0;
        public List<ProjectTemplateDto> Result { set; get; } = new List<ProjectTemplateDto>();
    }
}
