using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListSchedulingV1PriorityClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListSchedulingV1PriorityClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListSchedulingV1PriorityClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListSchedulingV1PriorityClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListSchedulingV1PriorityClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListSchedulingV1PriorityClassErrorResponse : IErrorResponse<ListSchedulingV1PriorityClassError>
{
    public static ListSchedulingV1PriorityClassErrorResponse Instance { get; } = new();

    private ListSchedulingV1PriorityClassErrorResponse()
    {
    }

    public Task<ListSchedulingV1PriorityClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListSchedulingV1PriorityClassError.Create(response, ct);
}
