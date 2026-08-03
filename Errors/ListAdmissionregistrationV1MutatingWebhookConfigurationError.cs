using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAdmissionregistrationV1MutatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAdmissionregistrationV1MutatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAdmissionregistrationV1MutatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAdmissionregistrationV1MutatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAdmissionregistrationV1MutatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse : IErrorResponse<ListAdmissionregistrationV1MutatingWebhookConfigurationError>
{
    public static ListAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private ListAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<ListAdmissionregistrationV1MutatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListAdmissionregistrationV1MutatingWebhookConfigurationError.Create(response, ct);
}
