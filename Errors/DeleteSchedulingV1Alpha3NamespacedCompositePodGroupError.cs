using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteSchedulingV1Alpha3NamespacedCompositePodGroupErrorResponse : IErrorResponse<DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError>
{
    public static DeleteSchedulingV1Alpha3NamespacedCompositePodGroupErrorResponse Instance { get; } = new();

    private DeleteSchedulingV1Alpha3NamespacedCompositePodGroupErrorResponse()
    {
    }

    public Task<DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteSchedulingV1Alpha3NamespacedCompositePodGroupError.Create(response, ct);
}
