using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceResourceV1DeviceTaintRuleStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceResourceV1DeviceTaintRuleStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceResourceV1DeviceTaintRuleStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceResourceV1DeviceTaintRuleStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceResourceV1DeviceTaintRuleStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceResourceV1DeviceTaintRuleStatusErrorResponse : IErrorResponse<ReplaceResourceV1DeviceTaintRuleStatusError>
{
    public static ReplaceResourceV1DeviceTaintRuleStatusErrorResponse Instance { get; } = new();

    private ReplaceResourceV1DeviceTaintRuleStatusErrorResponse()
    {
    }

    public Task<ReplaceResourceV1DeviceTaintRuleStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceResourceV1DeviceTaintRuleStatusError.Create(response, ct);
}
