using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Identity.Users;
using Domain.MissionTasks;

namespace Domain.UserTasks
{
    public class UserTask
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }
        public Guid UserId { get; set; }
    
        public MissionTask MissionTask { get; set; }
        public User User { get; set; }
    }
}