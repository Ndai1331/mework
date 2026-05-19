using System;

namespace Contract.ProjectMembers
{
    public class ProjectMemberDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ProjectId { get; set; }

        public string FullName { set; get; }
        public string PhoneNumber { set; get; }
        public string AvatarURL { set; get; }
        public string UserCode { set; get; }
    }
}