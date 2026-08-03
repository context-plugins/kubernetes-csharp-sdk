using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1ValidatingWebhookConfigurationListErrorResponse : IErrorResponse<WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError>
{
    public static WatchAdmissionregistrationV1ValidatingWebhookConfigurationListErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1ValidatingWebhookConfigurationListErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1ValidatingWebhookConfigurationListError.Create(response, ct);
}
