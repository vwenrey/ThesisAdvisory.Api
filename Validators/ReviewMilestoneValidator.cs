using FluentValidation;
using ThesisAdvisory.Api.DTOs;

namespace ThesisAdvisory.Api.Validators;

public class ReviewMilestoneValidator : AbstractValidator<ReviewMilestoneDto>
{
    private static readonly string[] AllowedStatuses = ["Approved", "RevisionRequired"];

    public ReviewMilestoneValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Durum boş bırakılamaz.")
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Durum yalnızca Approved veya RevisionRequired olabilir.");

        RuleFor(x => x.AdvisorFeedback)
            .NotEmpty().WithMessage("Danışman geri bildirimi zorunludur.")
            .MinimumLength(5).WithMessage("Danışman geri bildirimi en az 5 karakter olmalıdır.")
            .MaximumLength(1000).WithMessage("Danışman geri bildirimi en fazla 1000 karakter olabilir.");
    }
}