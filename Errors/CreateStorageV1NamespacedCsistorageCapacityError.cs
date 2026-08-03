using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateStorageV1NamespacedCsistorageCapacityError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateStorageV1NamespacedCsistorageCapacityError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateStorageV1NamespacedCsistorageCapacityError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateStorageV1NamespacedCsistorageCapacityError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateStorageV1NamespacedCsistorageCapacityError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateStorageV1NamespacedCsistorageCapacityErrorResponse : IErrorResponse<CreateStorageV1NamespacedCsistorageCapacityError>
{
    public static CreateStorageV1NamespacedCsistorageCapacityErrorResponse Instance { get; } = new();

    private CreateStorageV1NamespacedCsistorageCapacityErrorResponse()
    {
    }

    public Task<CreateStorageV1NamespacedCsistorageCapacityError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateStorageV1NamespacedCsistorageCapacityError.Create(response, ct);
}
