using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateStorageV1CsidriverErrorResponse : IErrorResponse<CreateStorageV1CsidriverError>
{
    public static CreateStorageV1CsidriverErrorResponse Instance { get; } = new();

    private CreateStorageV1CsidriverErrorResponse()
    {
    }

    public Task<CreateStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateStorageV1CsidriverError.Create(response, ct);
}
