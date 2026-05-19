using Contract.MissonTasks;
using FluentValidation;
using WebClient.LanguageResources;
using WebClient.Pages.Admin;

namespace WebClient.Validator
{
    public class TaskValidator : AbstractValidator<CreateMissionTaskDto>
    {
        public TaskValidator(JsonStringLocalizer L)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage(L["Validator.IsRequired"]);
            RuleFor(x => x.ProjectId).NotEmpty().WithMessage(L["Validator.IsRequired"]).NotNull().WithMessage(L["Validator.IsRequired"]);

        }
    }
    //175
    public class UpdateTaskValidator : AbstractValidator<UpdateProjectTaskViewModel>
    {
        public UpdateTaskValidator(JsonStringLocalizer L)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage(L["Validator.IsRequired"]);
            RuleFor(x => x.ProjectId).NotEmpty().WithMessage(L["Validator.IsRequired"]).NotNull().WithMessage(L["Validator.IsRequired"]);

        }
    }
}