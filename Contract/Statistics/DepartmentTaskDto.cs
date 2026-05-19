using System.Collections.Generic;
using Contract.Departments;
using Contract.MissonTasks;

namespace Contract.Statistics
{
    public class DepartmentTaskDto
    {
        public BasicDepartmentInfoDto Department { get; set; } = new BasicDepartmentInfoDto();
        public List<BasicTaskInfoDto> TaskInfos { get; set; } = new List<BasicTaskInfoDto>();
    }
    
    
  
}