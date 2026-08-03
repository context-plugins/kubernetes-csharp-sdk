using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse : IErrorResponse<ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError>
{
    public static ReplaceAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private ReplaceAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAdmissionregistrationV1MutatingAdmissionPolicyError.Create(response, ct);
}
