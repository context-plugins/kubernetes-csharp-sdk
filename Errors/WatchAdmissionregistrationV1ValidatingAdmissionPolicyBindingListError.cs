using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListErrorResponse : IErrorResponse<WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError>
{
    public static WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingListError.Create(response, ct);
}
