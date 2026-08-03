using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchResourceV1DeviceTaintRuleStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchResourceV1DeviceTaintRuleStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchResourceV1DeviceTaintRuleStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchResourceV1DeviceTaintRuleStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchResourceV1DeviceTaintRuleStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchResourceV1DeviceTaintRuleStatusErrorResponse : IErrorResponse<PatchResourceV1DeviceTaintRuleStatusError>
{
    public static PatchResourceV1DeviceTaintRuleStatusErrorResponse Instance { get; } = new();

    private PatchResourceV1DeviceTaintRuleStatusErrorResponse()
    {
    }

    public Task<PatchResourceV1DeviceTaintRuleStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchResourceV1DeviceTaintRuleStatusError.Create(response, ct);
}
