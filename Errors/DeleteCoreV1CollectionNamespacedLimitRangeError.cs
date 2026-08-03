using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedLimitRangeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedLimitRangeError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedLimitRangeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedLimitRangeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedLimitRangeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedLimitRangeErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedLimitRangeError>
{
    public static DeleteCoreV1CollectionNamespacedLimitRangeErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedLimitRangeErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedLimitRangeError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1CollectionNamespacedLimitRangeError.Create(response, ct);
}
