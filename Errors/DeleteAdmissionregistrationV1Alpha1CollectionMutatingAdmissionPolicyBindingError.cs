using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingErrorResponse : IErrorResponse<DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError>
{
    public static DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingErrorResponse Instance { get; } = new();

    private DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingErrorResponse()
    {
    }

    public Task<DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAdmissionregistrationV1Alpha1CollectionMutatingAdmissionPolicyBindingError.Create(response, ct);
}
