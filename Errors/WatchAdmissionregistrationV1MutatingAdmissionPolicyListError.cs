using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1MutatingAdmissionPolicyListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1MutatingAdmissionPolicyListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1MutatingAdmissionPolicyListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1MutatingAdmissionPolicyListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1MutatingAdmissionPolicyListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1MutatingAdmissionPolicyListErrorResponse : IErrorResponse<WatchAdmissionregistrationV1MutatingAdmissionPolicyListError>
{
    public static WatchAdmissionregistrationV1MutatingAdmissionPolicyListErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1MutatingAdmissionPolicyListErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1MutatingAdmissionPolicyListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1MutatingAdmissionPolicyListError.Create(response, ct);
}
