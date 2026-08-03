using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse : IErrorResponse<WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError>
{
    public static WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse Instance { get; } = new();

    private WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingErrorResponse()
    {
    }

    public Task<WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAdmissionregistrationV1ValidatingAdmissionPolicyBindingError.Create(response, ct);
}
