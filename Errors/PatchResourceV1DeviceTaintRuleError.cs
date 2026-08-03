using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchResourceV1DeviceTaintRuleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchResourceV1DeviceTaintRuleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchResourceV1DeviceTaintRuleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchResourceV1DeviceTaintRuleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchResourceV1DeviceTaintRuleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchResourceV1DeviceTaintRuleErrorResponse : IErrorResponse<PatchResourceV1DeviceTaintRuleError>
{
    public static PatchResourceV1DeviceTaintRuleErrorResponse Instance { get; } = new();

    private PatchResourceV1DeviceTaintRuleErrorResponse()
    {
    }

    public Task<PatchResourceV1DeviceTaintRuleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchResourceV1DeviceTaintRuleError.Create(response, ct);
}
