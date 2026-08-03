using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadResourceV1DeviceTaintRuleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadResourceV1DeviceTaintRuleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadResourceV1DeviceTaintRuleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadResourceV1DeviceTaintRuleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadResourceV1DeviceTaintRuleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadResourceV1DeviceTaintRuleErrorResponse : IErrorResponse<ReadResourceV1DeviceTaintRuleError>
{
    public static ReadResourceV1DeviceTaintRuleErrorResponse Instance { get; } = new();

    private ReadResourceV1DeviceTaintRuleErrorResponse()
    {
    }

    public Task<ReadResourceV1DeviceTaintRuleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadResourceV1DeviceTaintRuleError.Create(response, ct);
}
