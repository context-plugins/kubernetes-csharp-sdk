using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteApiextensionsV1CollectionCustomResourceDefinitionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteApiextensionsV1CollectionCustomResourceDefinitionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteApiextensionsV1CollectionCustomResourceDefinitionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteApiextensionsV1CollectionCustomResourceDefinitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteApiextensionsV1CollectionCustomResourceDefinitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteApiextensionsV1CollectionCustomResourceDefinitionErrorResponse : IErrorResponse<DeleteApiextensionsV1CollectionCustomResourceDefinitionError>
{
    public static DeleteApiextensionsV1CollectionCustomResourceDefinitionErrorResponse Instance { get; } = new();

    private DeleteApiextensionsV1CollectionCustomResourceDefinitionErrorResponse()
    {
    }

    public Task<DeleteApiextensionsV1CollectionCustomResourceDefinitionError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteApiextensionsV1CollectionCustomResourceDefinitionError.Create(response, ct);
}
