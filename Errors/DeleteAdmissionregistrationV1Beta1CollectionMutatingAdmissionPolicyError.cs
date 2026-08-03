using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyErrorResponse : IErrorResponse<DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError>
{
    public static DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAdmissionregistrationV1Beta1CollectionMutatingAdmissionPolicyError.Create(response, ct);
}
