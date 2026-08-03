using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListErrorResponse : IErrorResponse<WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError>
{
    public static WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1Alpha1MutatingAdmissionPolicyListError.Create(response, ct);
}
