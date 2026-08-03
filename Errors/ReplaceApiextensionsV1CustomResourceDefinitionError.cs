using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceApiextensionsV1CustomResourceDefinitionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceApiextensionsV1CustomResourceDefinitionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceApiextensionsV1CustomResourceDefinitionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceApiextensionsV1CustomResourceDefinitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceApiextensionsV1CustomResourceDefinitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceApiextensionsV1CustomResourceDefinitionErrorResponse : IErrorResponse<ReplaceApiextensionsV1CustomResourceDefinitionError>
{
    public static ReplaceApiextensionsV1CustomResourceDefinitionErrorResponse Instance { get; } = new();

    private ReplaceApiextensionsV1CustomResourceDefinitionErrorResponse()
    {
    }

    public Task<ReplaceApiextensionsV1CustomResourceDefinitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceApiextensionsV1CustomResourceDefinitionError.Create(response, ct);
}
