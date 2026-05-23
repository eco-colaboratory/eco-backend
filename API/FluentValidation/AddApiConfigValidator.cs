using Application.DTOs.ApiConfig;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddApiConfigValidator : AbstractValidator<AddApiConfigRequest>
    {
        public AddApiConfigValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.BaseUrl)
                .NotEmpty().WithMessage("BaseUrl is required.");
                //.Must(BeValidUrl).WithMessage("BaseUrl must be a valid URL.");

            RuleFor(x => x.ApiKey)
                .NotEmpty().WithMessage("ApiKey is required.");

            RuleFor(x => x.RefreshInterval)
                .GreaterThan(0).WithMessage("RefreshInterval must be greater than 0.");
        }

        private static bool BeValidUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var result)
            && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}
