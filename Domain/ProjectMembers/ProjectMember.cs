using System;
using Domain.Identity.Users;
using Domain.Projects;

namespace Domain.ProjectMembers
{
    public class ProjectMember
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ProjectId { get; set; }


        public User User { get; set; }
        public Project Project { get; set; }
    }
}