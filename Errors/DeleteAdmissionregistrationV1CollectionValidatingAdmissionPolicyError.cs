using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyErrorResponse : IErrorResponse<DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError>
{
    public static DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAdmissionregistrationV1CollectionValidatingAdmissionPolicyError.Create(response, ct);
}
