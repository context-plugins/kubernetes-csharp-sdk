using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyErrorResponse : IErrorResponse<ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError>
{
    public static ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListAdmissionregistrationV1Beta1MutatingAdmissionPolicyError.Create(response, ct);
}
