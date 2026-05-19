namespace Contract.TaskTemplates
{
    public class TaskTemplateResponseDto
    {
        public int TotalItem { set; get; } = 0;
        public List<TaskTemplateDto> Result { set; get; } = new List<TaskTemplateDto>();
    }
}
