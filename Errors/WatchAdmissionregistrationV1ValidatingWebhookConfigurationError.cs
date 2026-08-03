using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1ValidatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1ValidatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1ValidatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1ValidatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1ValidatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse : IErrorResponse<WatchAdmissionregistrationV1ValidatingWebhookConfigurationError>
{
    public static WatchAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1ValidatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1ValidatingWebhookConfigurationError.Create(response, ct);
}
