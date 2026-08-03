using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespaceStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespaceStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespaceStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespaceStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespaceStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespaceStatusErrorResponse : IErrorResponse<ReadCoreV1NamespaceStatusError>
{
    public static ReadCoreV1NamespaceStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespaceStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespaceStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespaceStatusError.Create(response, ct);
}
