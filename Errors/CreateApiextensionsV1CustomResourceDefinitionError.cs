using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateApiextensionsV1CustomResourceDefinitionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateApiextensionsV1CustomResourceDefinitionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateApiextensionsV1CustomResourceDefinitionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateApiextensionsV1CustomResourceDefinitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateApiextensionsV1CustomResourceDefinitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateApiextensionsV1CustomResourceDefinitionErrorResponse : IErrorResponse<CreateApiextensionsV1CustomResourceDefinitionError>
{
    public static CreateApiextensionsV1CustomResourceDefinitionErrorResponse Instance { get; } = new();

    private CreateApiextensionsV1CustomResourceDefinitionErrorResponse()
    {
    }

    public Task<CreateApiextensionsV1CustomResourceDefinitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateApiextensionsV1CustomResourceDefinitionError.Create(response, ct);
}
