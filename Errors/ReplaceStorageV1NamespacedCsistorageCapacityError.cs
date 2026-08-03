using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStorageV1NamespacedCsistorageCapacityError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStorageV1NamespacedCsistorageCapacityError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStorageV1NamespacedCsistorageCapacityError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStorageV1NamespacedCsistorageCapacityError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStorageV1NamespacedCsistorageCapacityError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStorageV1NamespacedCsistorageCapacityErrorResponse : IErrorResponse<ReplaceStorageV1NamespacedCsistorageCapacityError>
{
    public static ReplaceStorageV1NamespacedCsistorageCapacityErrorResponse Instance { get; } = new();

    private ReplaceStorageV1NamespacedCsistorageCapacityErrorResponse()
    {
    }

    public Task<ReplaceStorageV1NamespacedCsistorageCapacityError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceStorageV1NamespacedCsistorageCapacityError.Create(response, ct);
}
