using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse : IErrorResponse<PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError>
{
    public static PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse Instance { get; } = new();

    private PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse()
    {
    }

    public Task<PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError.Create(response, ct);
}
