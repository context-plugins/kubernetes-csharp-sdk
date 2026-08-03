using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAdmissionregistrationV1ValidatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAdmissionregistrationV1ValidatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAdmissionregistrationV1ValidatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAdmissionregistrationV1ValidatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAdmissionregistrationV1ValidatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse : IErrorResponse<ListAdmissionregistrationV1ValidatingAdmissionPolicyError>
{
    public static ListAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private ListAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<ListAdmissionregistrationV1ValidatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListAdmissionregistrationV1ValidatingAdmissionPolicyError.Create(response, ct);
}
