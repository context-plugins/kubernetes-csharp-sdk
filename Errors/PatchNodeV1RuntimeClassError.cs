using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchNodeV1RuntimeClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchNodeV1RuntimeClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchNodeV1RuntimeClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchNodeV1RuntimeClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchNodeV1RuntimeClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchNodeV1RuntimeClassErrorResponse : IErrorResponse<PatchNodeV1RuntimeClassError>
{
    public static PatchNodeV1RuntimeClassErrorResponse Instance { get; } = new();

    private PatchNodeV1RuntimeClassErrorResponse()
    {
    }

    public Task<PatchNodeV1RuntimeClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchNodeV1RuntimeClassError.Create(response, ct);
}
