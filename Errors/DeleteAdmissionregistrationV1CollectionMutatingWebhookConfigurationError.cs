using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationErrorResponse : IErrorResponse<DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError>
{
    public static DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationErrorResponse Instance { get; } = new();

    private DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationErrorResponse()
    {
    }

    public Task<DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAdmissionregistrationV1CollectionMutatingWebhookConfigurationError.Create(response, ct);
}
