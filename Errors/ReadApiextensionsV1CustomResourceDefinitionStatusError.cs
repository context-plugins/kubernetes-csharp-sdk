using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadApiextensionsV1CustomResourceDefinitionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadApiextensionsV1CustomResourceDefinitionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadApiextensionsV1CustomResourceDefinitionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadApiextensionsV1CustomResourceDefinitionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadApiextensionsV1CustomResourceDefinitionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadApiextensionsV1CustomResourceDefinitionStatusErrorResponse : IErrorResponse<ReadApiextensionsV1CustomResourceDefinitionStatusError>
{
    public static ReadApiextensionsV1CustomResourceDefinitionStatusErrorResponse Instance { get; } = new();

    private ReadApiextensionsV1CustomResourceDefinitionStatusErrorResponse()
    {
    }

    public Task<ReadApiextensionsV1CustomResourceDefinitionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadApiextensionsV1CustomResourceDefinitionStatusError.Create(response, ct);
}
