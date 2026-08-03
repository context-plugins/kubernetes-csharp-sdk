using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchApiextensionsV1CustomResourceDefinitionListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchApiextensionsV1CustomResourceDefinitionListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchApiextensionsV1CustomResourceDefinitionListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchApiextensionsV1CustomResourceDefinitionListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchApiextensionsV1CustomResourceDefinitionListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchApiextensionsV1CustomResourceDefinitionListErrorResponse : IErrorResponse<WatchApiextensionsV1CustomResourceDefinitionListError>
{
    public static WatchApiextensionsV1CustomResourceDefinitionListErrorResponse Instance { get; } = new();

    private WatchApiextensionsV1CustomResourceDefinitionListErrorResponse()
    {
    }

    public Task<WatchApiextensionsV1CustomResourceDefinitionListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchApiextensionsV1CustomResourceDefinitionListError.Create(response, ct);
}
