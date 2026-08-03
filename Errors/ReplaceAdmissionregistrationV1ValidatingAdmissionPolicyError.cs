using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse : IErrorResponse<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError>
{
    public static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyError.Create(response, ct);
}
