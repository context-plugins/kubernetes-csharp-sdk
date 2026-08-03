using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadInternalApiserverV1Alpha1StorageVersionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadInternalApiserverV1Alpha1StorageVersionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadInternalApiserverV1Alpha1StorageVersionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadInternalApiserverV1Alpha1StorageVersionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadInternalApiserverV1Alpha1StorageVersionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadInternalApiserverV1Alpha1StorageVersionStatusErrorResponse : IErrorResponse<ReadInternalApiserverV1Alpha1StorageVersionStatusError>
{
    public static ReadInternalApiserverV1Alpha1StorageVersionStatusErrorResponse Instance { get; } = new();

    private ReadInternalApiserverV1Alpha1StorageVersionStatusErrorResponse()
    {
    }

    public Task<ReadInternalApiserverV1Alpha1StorageVersionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadInternalApiserverV1Alpha1StorageVersionStatusError.Create(response, ct);
}
