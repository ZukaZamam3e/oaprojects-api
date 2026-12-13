using FluentValidation;
using OAProjects.Models.ShowLogger.Models.VinylRecord;

namespace OAProjects.API.Validators.ShowLogger.VinylRecord;

public class VinylRecordValidator : AbstractValidator<VinylRecordModel>
{
    public VinylRecordValidator()
    {
        RuleFor(x => x.Artist).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AlbumTitle).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CostAmt).GreaterThanOrEqualTo(0).When(x => x.CostAmt.HasValue);
        RuleFor(x => x.Notes).MaximumLength(250);
    }
}
