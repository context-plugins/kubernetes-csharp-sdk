using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1DeviceClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1DeviceClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1DeviceClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1DeviceClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1DeviceClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1DeviceClassErrorResponse : IErrorResponse<DeleteResourceV1DeviceClassError>
{
    public static DeleteResourceV1DeviceClassErrorResponse Instance { get; } = new();

    private DeleteResourceV1DeviceClassErrorResponse()
    {
    }

    public Task<DeleteResourceV1DeviceClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteResourceV1DeviceClassError.Create(response, ct);
}
