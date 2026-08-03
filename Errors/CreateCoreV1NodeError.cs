using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NodeErrorResponse : IErrorResponse<CreateCoreV1NodeError>
{
    public static CreateCoreV1NodeErrorResponse Instance { get; } = new();

    private CreateCoreV1NodeErrorResponse()
    {
    }

    public Task<CreateCoreV1NodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NodeError.Create(response, ct);
}
