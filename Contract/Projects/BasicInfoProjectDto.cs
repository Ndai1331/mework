using System;
using Core.Enum;

namespace Contract.Projects
{
    public class BasicInfoProjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public ProjectStatusType ProjectStatusType { get; set; } 

    }
}