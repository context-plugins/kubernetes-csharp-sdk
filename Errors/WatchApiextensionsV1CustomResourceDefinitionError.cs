using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchApiextensionsV1CustomResourceDefinitionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchApiextensionsV1CustomResourceDefinitionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchApiextensionsV1CustomResourceDefinitionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchApiextensionsV1CustomResourceDefinitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchApiextensionsV1CustomResourceDefinitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchApiextensionsV1CustomResourceDefinitionErrorResponse : IErrorResponse<WatchApiextensionsV1CustomResourceDefinitionError>
{
    public static WatchApiextensionsV1CustomResourceDefinitionErrorResponse Instance { get; } = new();

    private WatchApiextensionsV1CustomResourceDefinitionErrorResponse()
    {
    }

    public Task<WatchApiextensionsV1CustomResourceDefinitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchApiextensionsV1CustomResourceDefinitionError.Create(response, ct);
}
