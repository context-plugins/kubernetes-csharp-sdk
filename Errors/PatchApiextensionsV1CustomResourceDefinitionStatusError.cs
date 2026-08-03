using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchApiextensionsV1CustomResourceDefinitionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchApiextensionsV1CustomResourceDefinitionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchApiextensionsV1CustomResourceDefinitionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchApiextensionsV1CustomResourceDefinitionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchApiextensionsV1CustomResourceDefinitionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchApiextensionsV1CustomResourceDefinitionStatusErrorResponse : IErrorResponse<PatchApiextensionsV1CustomResourceDefinitionStatusError>
{
    public static PatchApiextensionsV1CustomResourceDefinitionStatusErrorResponse Instance { get; } = new();

    private PatchApiextensionsV1CustomResourceDefinitionStatusErrorResponse()
    {
    }

    public Task<PatchApiextensionsV1CustomResourceDefinitionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchApiextensionsV1CustomResourceDefinitionStatusError.Create(response, ct);
}
