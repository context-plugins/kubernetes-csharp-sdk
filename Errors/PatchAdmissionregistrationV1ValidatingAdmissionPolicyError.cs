using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAdmissionregistrationV1ValidatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAdmissionregistrationV1ValidatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAdmissionregistrationV1ValidatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAdmissionregistrationV1ValidatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAdmissionregistrationV1ValidatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse : IErrorResponse<PatchAdmissionregistrationV1ValidatingAdmissionPolicyError>
{
    public static PatchAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private PatchAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<PatchAdmissionregistrationV1ValidatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchAdmissionregistrationV1ValidatingAdmissionPolicyError.Create(response, ct);
}
