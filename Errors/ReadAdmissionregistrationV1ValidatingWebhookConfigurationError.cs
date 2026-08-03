using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAdmissionregistrationV1ValidatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAdmissionregistrationV1ValidatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAdmissionregistrationV1ValidatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAdmissionregistrationV1ValidatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAdmissionregistrationV1ValidatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse : IErrorResponse<ReadAdmissionregistrationV1ValidatingWebhookConfigurationError>
{
    public static ReadAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private ReadAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<ReadAdmissionregistrationV1ValidatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAdmissionregistrationV1ValidatingWebhookConfigurationError.Create(response, ct);
}
