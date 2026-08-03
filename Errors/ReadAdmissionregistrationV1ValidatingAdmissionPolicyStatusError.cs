using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse : IErrorResponse<ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError>
{
    public static ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse Instance { get; } = new();

    private ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusErrorResponse()
    {
    }

    public Task<ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAdmissionregistrationV1ValidatingAdmissionPolicyStatusError.Create(response, ct);
}
