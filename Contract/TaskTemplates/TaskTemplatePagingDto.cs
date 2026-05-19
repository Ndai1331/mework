namespace Contract.TaskTemplates
{
    public class TaskTemplatePagingDto : BaseFilterPagingDto
    {
        public string? TaskName { get; set; }
        public string? ProjectName { get; set; }
        public string? Note { get; set; }
        public Guid? CreateById { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
