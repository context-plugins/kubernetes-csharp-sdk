using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteInternalApiserverV1Alpha1CollectionStorageVersionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteInternalApiserverV1Alpha1CollectionStorageVersionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteInternalApiserverV1Alpha1CollectionStorageVersionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteInternalApiserverV1Alpha1CollectionStorageVersionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteInternalApiserverV1Alpha1CollectionStorageVersionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteInternalApiserverV1Alpha1CollectionStorageVersionErrorResponse : IErrorResponse<DeleteInternalApiserverV1Alpha1CollectionStorageVersionError>
{
    public static DeleteInternalApiserverV1Alpha1CollectionStorageVersionErrorResponse Instance { get; } = new();

    private DeleteInternalApiserverV1Alpha1CollectionStorageVersionErrorResponse()
    {
    }

    public Task<DeleteInternalApiserverV1Alpha1CollectionStorageVersionError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteInternalApiserverV1Alpha1CollectionStorageVersionError.Create(response, ct);
}
