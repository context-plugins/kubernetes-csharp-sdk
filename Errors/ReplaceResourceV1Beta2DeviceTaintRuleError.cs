using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceResourceV1Beta2DeviceTaintRuleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceResourceV1Beta2DeviceTaintRuleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceResourceV1Beta2DeviceTaintRuleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceResourceV1Beta2DeviceTaintRuleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceResourceV1Beta2DeviceTaintRuleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceResourceV1Beta2DeviceTaintRuleErrorResponse : IErrorResponse<ReplaceResourceV1Beta2DeviceTaintRuleError>
{
    public static ReplaceResourceV1Beta2DeviceTaintRuleErrorResponse Instance { get; } = new();

    private ReplaceResourceV1Beta2DeviceTaintRuleErrorResponse()
    {
    }

    public Task<ReplaceResourceV1Beta2DeviceTaintRuleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceResourceV1Beta2DeviceTaintRuleError.Create(response, ct);
}
