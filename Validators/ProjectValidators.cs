using FluentValidation;
using ThesisAdvisory.Api.DTOs;

namespace ThesisAdvisory.Api.Validators;

public sealed class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tez başlığı boş bırakılamaz.")
            .MinimumLength(3).WithMessage("Tez başlığı en az 3 karakter olmalıdır.")
            .MaximumLength(200).WithMessage("Tez başlığı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Summary)
            .NotEmpty().WithMessage("Tez özeti boş bırakılamaz.")
            .MinimumLength(5).WithMessage("Tez özeti en az 5 karakter olmalıdır.")
            .MaximumLength(2000).WithMessage("Tez özeti en fazla 2000 karakter olabilir.");

        RuleFor(x => x.AdvisorId)
            .NotEqual(Guid.Empty).WithMessage("Geçerli bir danışman (AdvisorId) seçilmelidir.");
    }
}

public sealed class UpdateProjectStatusRequestValidator : AbstractValidator<UpdateProjectStatusRequest>
{
    private static readonly string[] AllowedStatuses =
        ["Draft", "InReview", "RevisionRequired", "Approved", "Rejected"];

    public UpdateProjectStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Durum alanı zorunludur.")
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Geçersiz proje durumu.");
    }
}