using System;

namespace Contract.Projects
{
    public class ParticipantCheckingRequestDto
    {
        public Guid UserId { get; set; }
        public Guid ProjectId { get; set; }
    }
}