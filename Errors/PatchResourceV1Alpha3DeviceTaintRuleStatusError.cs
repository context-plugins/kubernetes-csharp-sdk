using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchResourceV1Alpha3DeviceTaintRuleStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchResourceV1Alpha3DeviceTaintRuleStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchResourceV1Alpha3DeviceTaintRuleStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchResourceV1Alpha3DeviceTaintRuleStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchResourceV1Alpha3DeviceTaintRuleStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchResourceV1Alpha3DeviceTaintRuleStatusErrorResponse : IErrorResponse<PatchResourceV1Alpha3DeviceTaintRuleStatusError>
{
    public static PatchResourceV1Alpha3DeviceTaintRuleStatusErrorResponse Instance { get; } = new();

    private PatchResourceV1Alpha3DeviceTaintRuleStatusErrorResponse()
    {
    }

    public Task<PatchResourceV1Alpha3DeviceTaintRuleStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchResourceV1Alpha3DeviceTaintRuleStatusError.Create(response, ct);
}
