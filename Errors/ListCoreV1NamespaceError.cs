using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespaceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespaceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespaceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespaceError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespaceErrorResponse : IErrorResponse<ListCoreV1NamespaceError>
{
    public static ListCoreV1NamespaceErrorResponse Instance { get; } = new();

    private ListCoreV1NamespaceErrorResponse()
    {
    }

    public Task<ListCoreV1NamespaceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespaceError.Create(response, ct);
}
