using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAdmissionregistrationV1ValidatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAdmissionregistrationV1ValidatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAdmissionregistrationV1ValidatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAdmissionregistrationV1ValidatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAdmissionregistrationV1ValidatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse : IErrorResponse<CreateAdmissionregistrationV1ValidatingWebhookConfigurationError>
{
    public static CreateAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private CreateAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<CreateAdmissionregistrationV1ValidatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CreateAdmissionregistrationV1ValidatingWebhookConfigurationError.Create(response, ct);
}
