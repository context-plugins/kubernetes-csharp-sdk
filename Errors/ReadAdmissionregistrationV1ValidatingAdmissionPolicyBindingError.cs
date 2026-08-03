using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse : IErrorResponse<ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError>
{
    public static ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse Instance { get; } = new();

    private ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse()
    {
    }

    public Task<ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAdmissionregistrationV1ValidatingAdmissionPolicyBindingError.Create(response, ct);
}
