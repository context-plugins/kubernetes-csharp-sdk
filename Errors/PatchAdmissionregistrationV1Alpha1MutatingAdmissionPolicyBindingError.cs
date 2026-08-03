using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingErrorResponse : IErrorResponse<PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError>
{
    public static PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingErrorResponse Instance { get; } = new();

    private PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingErrorResponse()
    {
    }

    public Task<PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingError.Create(response, ct);
}
