using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse : IErrorResponse<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError>
{
    public static ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse Instance { get; } = new();

    private ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse()
    {
    }

    public Task<ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAdmissionregistrationV1ValidatingAdmissionPolicyBindingError.Create(response, ct);
}
