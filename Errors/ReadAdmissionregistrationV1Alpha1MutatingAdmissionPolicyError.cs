using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyErrorResponse : IErrorResponse<ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError>
{
    public static ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError.Create(response, ct);
}
