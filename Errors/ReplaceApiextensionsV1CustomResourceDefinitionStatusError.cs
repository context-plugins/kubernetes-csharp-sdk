using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceApiextensionsV1CustomResourceDefinitionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceApiextensionsV1CustomResourceDefinitionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceApiextensionsV1CustomResourceDefinitionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceApiextensionsV1CustomResourceDefinitionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceApiextensionsV1CustomResourceDefinitionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceApiextensionsV1CustomResourceDefinitionStatusErrorResponse : IErrorResponse<ReplaceApiextensionsV1CustomResourceDefinitionStatusError>
{
    public static ReplaceApiextensionsV1CustomResourceDefinitionStatusErrorResponse Instance { get; } = new();

    private ReplaceApiextensionsV1CustomResourceDefinitionStatusErrorResponse()
    {
    }

    public Task<ReplaceApiextensionsV1CustomResourceDefinitionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceApiextensionsV1CustomResourceDefinitionStatusError.Create(response, ct);
}
