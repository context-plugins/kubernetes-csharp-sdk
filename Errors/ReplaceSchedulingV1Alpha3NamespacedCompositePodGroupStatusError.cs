using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusErrorResponse : IErrorResponse<ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError>
{
    public static ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusErrorResponse Instance { get; } = new();

    private ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusErrorResponse()
    {
    }

    public Task<ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceSchedulingV1Alpha3NamespacedCompositePodGroupStatusError.Create(response, ct);
}
