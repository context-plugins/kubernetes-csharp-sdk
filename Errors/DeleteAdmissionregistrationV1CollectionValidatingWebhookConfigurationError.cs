using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationErrorResponse : IErrorResponse<DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError>
{
    public static DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAdmissionregistrationV1CollectionValidatingWebhookConfigurationError.Create(response, ct);
}
