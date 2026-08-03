using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchSchedulingV1PriorityClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchSchedulingV1PriorityClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchSchedulingV1PriorityClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchSchedulingV1PriorityClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchSchedulingV1PriorityClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchSchedulingV1PriorityClassErrorResponse : IErrorResponse<PatchSchedulingV1PriorityClassError>
{
    public static PatchSchedulingV1PriorityClassErrorResponse Instance { get; } = new();

    private PatchSchedulingV1PriorityClassErrorResponse()
    {
    }

    public Task<PatchSchedulingV1PriorityClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchSchedulingV1PriorityClassError.Create(response, ct);
}
