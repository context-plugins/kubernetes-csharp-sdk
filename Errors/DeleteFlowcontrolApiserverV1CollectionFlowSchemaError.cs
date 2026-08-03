using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteFlowcontrolApiserverV1CollectionFlowSchemaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteFlowcontrolApiserverV1CollectionFlowSchemaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteFlowcontrolApiserverV1CollectionFlowSchemaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteFlowcontrolApiserverV1CollectionFlowSchemaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteFlowcontrolApiserverV1CollectionFlowSchemaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteFlowcontrolApiserverV1CollectionFlowSchemaErrorResponse : IErrorResponse<DeleteFlowcontrolApiserverV1CollectionFlowSchemaError>
{
    public static DeleteFlowcontrolApiserverV1CollectionFlowSchemaErrorResponse Instance { get; } = new();

    private DeleteFlowcontrolApiserverV1CollectionFlowSchemaErrorResponse()
    {
    }

    public Task<DeleteFlowcontrolApiserverV1CollectionFlowSchemaError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteFlowcontrolApiserverV1CollectionFlowSchemaError.Create(response, ct);
}
