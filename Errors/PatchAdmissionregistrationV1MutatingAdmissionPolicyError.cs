using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAdmissionregistrationV1MutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAdmissionregistrationV1MutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAdmissionregistrationV1MutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAdmissionregistrationV1MutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAdmissionregistrationV1MutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse : IErrorResponse<PatchAdmissionregistrationV1MutatingAdmissionPolicyError>
{
    public static PatchAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private PatchAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<PatchAdmissionregistrationV1MutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchAdmissionregistrationV1MutatingAdmissionPolicyError.Create(response, ct);
}
