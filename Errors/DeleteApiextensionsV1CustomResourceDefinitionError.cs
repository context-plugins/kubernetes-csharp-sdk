using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteApiextensionsV1CustomResourceDefinitionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteApiextensionsV1CustomResourceDefinitionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteApiextensionsV1CustomResourceDefinitionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteApiextensionsV1CustomResourceDefinitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteApiextensionsV1CustomResourceDefinitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteApiextensionsV1CustomResourceDefinitionErrorResponse : IErrorResponse<DeleteApiextensionsV1CustomResourceDefinitionError>
{
    public static DeleteApiextensionsV1CustomResourceDefinitionErrorResponse Instance { get; } = new();

    private DeleteApiextensionsV1CustomResourceDefinitionErrorResponse()
    {
    }

    public Task<DeleteApiextensionsV1CustomResourceDefinitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteApiextensionsV1CustomResourceDefinitionError.Create(response, ct);
}
