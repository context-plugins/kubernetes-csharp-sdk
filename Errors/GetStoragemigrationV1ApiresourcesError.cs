using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetStoragemigrationV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetStoragemigrationV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetStoragemigrationV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetStoragemigrationV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetStoragemigrationV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetStoragemigrationV1ApiresourcesErrorResponse : IErrorResponse<GetStoragemigrationV1ApiresourcesError>
{
    public static GetStoragemigrationV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetStoragemigrationV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetStoragemigrationV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetStoragemigrationV1ApiresourcesError.Create(response, ct);
}
