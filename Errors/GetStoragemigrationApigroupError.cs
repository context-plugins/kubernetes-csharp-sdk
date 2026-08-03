using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetStoragemigrationApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetStoragemigrationApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetStoragemigrationApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetStoragemigrationApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetStoragemigrationApigroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetStoragemigrationApigroupErrorResponse : IErrorResponse<GetStoragemigrationApigroupError>
{
    public static GetStoragemigrationApigroupErrorResponse Instance { get; } = new();

    private GetStoragemigrationApigroupErrorResponse()
    {
    }

    public Task<GetStoragemigrationApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetStoragemigrationApigroupError.Create(response, ct);
}
