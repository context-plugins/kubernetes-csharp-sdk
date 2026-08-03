using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateResourceV1Alpha3DeviceTaintRuleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateResourceV1Alpha3DeviceTaintRuleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateResourceV1Alpha3DeviceTaintRuleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateResourceV1Alpha3DeviceTaintRuleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateResourceV1Alpha3DeviceTaintRuleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateResourceV1Alpha3DeviceTaintRuleErrorResponse : IErrorResponse<CreateResourceV1Alpha3DeviceTaintRuleError>
{
    public static CreateResourceV1Alpha3DeviceTaintRuleErrorResponse Instance { get; } = new();

    private CreateResourceV1Alpha3DeviceTaintRuleErrorResponse()
    {
    }

    public Task<CreateResourceV1Alpha3DeviceTaintRuleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateResourceV1Alpha3DeviceTaintRuleError.Create(response, ct);
}
