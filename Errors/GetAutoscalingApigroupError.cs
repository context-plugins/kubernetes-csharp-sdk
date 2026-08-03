using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAutoscalingApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAutoscalingApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAutoscalingApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAutoscalingApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAutoscalingApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAutoscalingApigroupErrorResponse : IErrorResponse<GetAutoscalingApigroupError>
{
    public static GetAutoscalingApigroupErrorResponse Instance { get; } = new();

    private GetAutoscalingApigroupErrorResponse()
    {
    }

    public Task<GetAutoscalingApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAutoscalingApigroupError.Create(response, ct);
}
