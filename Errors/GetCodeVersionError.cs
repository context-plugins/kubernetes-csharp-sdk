using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCodeVersionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCodeVersionError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCodeVersionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCodeVersionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCodeVersionError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCodeVersionErrorResponse : IErrorResponse<GetCodeVersionError>
{
    public static GetCodeVersionErrorResponse Instance { get; } = new();

    private GetCodeVersionErrorResponse()
    {
    }

    public Task<GetCodeVersionError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCodeVersionError.Create(response, ct);
}
