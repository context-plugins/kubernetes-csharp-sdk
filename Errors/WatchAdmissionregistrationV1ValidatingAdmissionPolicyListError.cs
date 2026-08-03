using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1ValidatingAdmissionPolicyListErrorResponse : IErrorResponse<WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError>
{
    public static WatchAdmissionregistrationV1ValidatingAdmissionPolicyListErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1ValidatingAdmissionPolicyListErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1ValidatingAdmissionPolicyListError.Create(response, ct);
}
