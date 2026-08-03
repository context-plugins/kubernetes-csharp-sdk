using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1MutatingWebhookConfigurationListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1MutatingWebhookConfigurationListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1MutatingWebhookConfigurationListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1MutatingWebhookConfigurationListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1MutatingWebhookConfigurationListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1MutatingWebhookConfigurationListErrorResponse : IErrorResponse<WatchAdmissionregistrationV1MutatingWebhookConfigurationListError>
{
    public static WatchAdmissionregistrationV1MutatingWebhookConfigurationListErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1MutatingWebhookConfigurationListErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1MutatingWebhookConfigurationListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1MutatingWebhookConfigurationListError.Create(response, ct);
}
