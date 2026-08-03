using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListApiextensionsV1CustomResourceDefinitionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListApiextensionsV1CustomResourceDefinitionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListApiextensionsV1CustomResourceDefinitionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListApiextensionsV1CustomResourceDefinitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListApiextensionsV1CustomResourceDefinitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListApiextensionsV1CustomResourceDefinitionErrorResponse : IErrorResponse<ListApiextensionsV1CustomResourceDefinitionError>
{
    public static ListApiextensionsV1CustomResourceDefinitionErrorResponse Instance { get; } = new();

    private ListApiextensionsV1CustomResourceDefinitionErrorResponse()
    {
    }

    public Task<ListApiextensionsV1CustomResourceDefinitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListApiextensionsV1CustomResourceDefinitionError.Create(response, ct);
}
