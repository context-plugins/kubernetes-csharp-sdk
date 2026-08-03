using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAdmissionregistrationV1ValidatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAdmissionregistrationV1ValidatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAdmissionregistrationV1ValidatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAdmissionregistrationV1ValidatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAdmissionregistrationV1ValidatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse : IErrorResponse<ListAdmissionregistrationV1ValidatingWebhookConfigurationError>
{
    public static ListAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private ListAdmissionregistrationV1ValidatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<ListAdmissionregistrationV1ValidatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListAdmissionregistrationV1ValidatingWebhookConfigurationError.Create(response, ct);
}
