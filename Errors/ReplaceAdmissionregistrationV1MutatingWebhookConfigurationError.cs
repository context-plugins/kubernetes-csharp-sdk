using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse : IErrorResponse<ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError>
{
    public static ReplaceAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private ReplaceAdmissionregistrationV1MutatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAdmissionregistrationV1MutatingWebhookConfigurationError.Create(response, ct);
}
