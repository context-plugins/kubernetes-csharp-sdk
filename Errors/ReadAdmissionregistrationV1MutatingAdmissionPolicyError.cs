using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAdmissionregistrationV1MutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAdmissionregistrationV1MutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAdmissionregistrationV1MutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAdmissionregistrationV1MutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAdmissionregistrationV1MutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse : IErrorResponse<ReadAdmissionregistrationV1MutatingAdmissionPolicyError>
{
    public static ReadAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private ReadAdmissionregistrationV1MutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<ReadAdmissionregistrationV1MutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadAdmissionregistrationV1MutatingAdmissionPolicyError.Create(response, ct);
}
