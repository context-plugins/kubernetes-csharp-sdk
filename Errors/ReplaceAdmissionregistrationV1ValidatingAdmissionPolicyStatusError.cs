using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse : IErrorResponse<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError>
{
    public static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse Instance { get; } = new();

    private ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse()
    {
    }

    public Task<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyStatusError.Create(response, ct);
}
