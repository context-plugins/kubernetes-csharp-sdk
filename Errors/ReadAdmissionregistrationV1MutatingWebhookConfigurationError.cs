using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAdmissionregistrationV1MutatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAdmissionregistrationV1MutatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAdmissionregistrationV1MutatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAdmissionregistrationV1MutatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAdmissionregistrationV1MutatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse : IErrorResponse<ReadAdmissionregistrationV1MutatingWebhookConfigurationError>
{
    public static ReadAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private ReadAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<ReadAdmissionregistrationV1MutatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAdmissionregistrationV1MutatingWebhookConfigurationError.Create(response, ct);
}
