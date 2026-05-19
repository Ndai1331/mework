using Blazorise;
using Contract.Identity.UserManager;
using Core.Enum;
using Microsoft.JSInterop;
using WebClient.Data.Chats.Conversation;
using Microsoft.AspNetCore.Components;
using Contract.MissonTasks;
using WebClient.Data.Chats.Message;
using WebClient.Exceptions;
using Contract.Projects;

using Color = MudBlazor.Color;
using WebClient.Data.Chats.Groups;
using Newtonsoft.Json;
using Radzen.Blazor;

namespace WebClient.Pages.Chat
{
    public partial class Chat
    {
        #region giao việc
        
        public async Task CreateTask(CreateMissionTaskDto NewTask)
        {
            try
            {
                var data=await _missionTaskService.CreateWithNavigationPropertiesAsync(NewTask);

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
       
        public async Task GetMyProjects(Guid? userId)
        {
            MyProjects = await _missionTaskService.LookUpProjects(
                new TaskProjectFilter() { UserId = userId ?? await GetUserIdAsync() }
            );
        }

        public Color SetColorByProjectStatus(ProjectStatusType status)
        {
            switch (status)
            {
                case ProjectStatusType.Pending:
                    {
                        return Color.Warning;
                    }
                case ProjectStatusType.InProcess:
                    {
                        return Color.Primary;
                    }
                    return Color.Warning;
            }

            return Color.Warning;
        }

        public Color SetColorByPriority(PriorityType type)
        {
            switch (type)
            {
                case PriorityType.Urgent:
                    {
                        return Color.Error;
                    }
                case PriorityType.High:
                    {
                        return Color.Secondary;
                    }
                case PriorityType.Low:
                    {
                        return Color.Default;
                    }
                case PriorityType.Normal:
                    {
                        return Color.Primary;
                    }
            }

            return Color.Primary;
        }

        public Color SetColorByTaskStatus(TaskStatusType taskStatus)
        {
            switch (taskStatus)
            {
                case TaskStatusType.Open:
                    {
                        return Color.Tertiary;
                    }
                case TaskStatusType.NeedReview:
                    {
                        return Color.Secondary;
                    }
                case TaskStatusType.Pending:
                    {
                        return Color.Warning;
                    }
                case TaskStatusType.InProcess:
                    {
                        return Color.Primary;
                    }

                case TaskStatusType.Rejected:
                    {
                        return Color.Error;
                    }

                case TaskStatusType.Completed:
                    {
                        return Color.Success;
                    }
                case TaskStatusType.Overdue:
                    {
                        return Color.Dark;
                    }
            }

            return Color.Warning;
        }

        #endregion
    }
}