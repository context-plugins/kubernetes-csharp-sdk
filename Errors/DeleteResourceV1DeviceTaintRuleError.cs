using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1DeviceTaintRuleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1DeviceTaintRuleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1DeviceTaintRuleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1DeviceTaintRuleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1DeviceTaintRuleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1DeviceTaintRuleErrorResponse : IErrorResponse<DeleteResourceV1DeviceTaintRuleError>
{
    public static DeleteResourceV1DeviceTaintRuleErrorResponse Instance { get; } = new();

    private DeleteResourceV1DeviceTaintRuleErrorResponse()
    {
    }

    public Task<DeleteResourceV1DeviceTaintRuleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteResourceV1DeviceTaintRuleError.Create(response, ct);
}
