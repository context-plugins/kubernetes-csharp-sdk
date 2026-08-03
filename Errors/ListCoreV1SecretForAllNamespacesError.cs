using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1SecretForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1SecretForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1SecretForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1SecretForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1SecretForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1SecretForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1SecretForAllNamespacesError>
{
    public static ListCoreV1SecretForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1SecretForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1SecretForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1SecretForAllNamespacesError.Create(response, ct);
}
