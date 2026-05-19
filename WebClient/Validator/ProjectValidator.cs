using Contract.Projects;
using FluentValidation;
using WebClient.LanguageResources;

namespace WebClient.Validator
{
    public class ProjectValidator : AbstractValidator<CreateUpdateProjectDto>
    {
        public ProjectValidator(JsonStringLocalizer localizer)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage(localizer["Validator.IsRequired"]);
        }
    }
}