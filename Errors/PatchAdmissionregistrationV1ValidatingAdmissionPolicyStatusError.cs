using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse : IErrorResponse<PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError>
{
    public static PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse Instance { get; } = new();

    private PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse()
    {
    }

    public Task<PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchAdmissionregistrationV1ValidatingAdmissionPolicyStatusError.Create(response, ct);
}
