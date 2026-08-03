using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1DeviceTaintRuleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1DeviceTaintRuleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1DeviceTaintRuleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1DeviceTaintRuleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1DeviceTaintRuleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1DeviceTaintRuleErrorResponse : IErrorResponse<ListResourceV1DeviceTaintRuleError>
{
    public static ListResourceV1DeviceTaintRuleErrorResponse Instance { get; } = new();

    private ListResourceV1DeviceTaintRuleErrorResponse()
    {
    }

    public Task<ListResourceV1DeviceTaintRuleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListResourceV1DeviceTaintRuleError.Create(response, ct);
}
