using Contract.Base;

namespace Contract.Signs.SignTemplates
{
    public class SignTemplateFilter : FilterPagingBase
    {
        public Guid? DepartmentByUserId { get; set; }
    }
}
