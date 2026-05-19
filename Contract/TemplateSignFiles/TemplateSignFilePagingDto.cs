namespace Contract.TemplateSignFiles
{
    public class TemplateSignFilePagingDto : BaseFilterPagingDto
    {
        public Guid? CreateById { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
