using FluentValidation;
using OAProjects.Models.ShowLogger.Requests.VinylRecord;

namespace OAProjects.API.Validators.ShowLogger.VinylRecord;

public class VinylRecordIdValidator : AbstractValidator<VinylRecordIdRequest>
{
    public VinylRecordIdValidator()
    {
        RuleFor(x => x.VinylRecordId).GreaterThan(0);
    }
}
