using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateSchedulingV1Alpha3NamespacedPodGroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateSchedulingV1Alpha3NamespacedPodGroupError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateSchedulingV1Alpha3NamespacedPodGroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateSchedulingV1Alpha3NamespacedPodGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateSchedulingV1Alpha3NamespacedPodGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateSchedulingV1Alpha3NamespacedPodGroupErrorResponse : IErrorResponse<CreateSchedulingV1Alpha3NamespacedPodGroupError>
{
    public static CreateSchedulingV1Alpha3NamespacedPodGroupErrorResponse Instance { get; } = new();

    private CreateSchedulingV1Alpha3NamespacedPodGroupErrorResponse()
    {
    }

    public Task<CreateSchedulingV1Alpha3NamespacedPodGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateSchedulingV1Alpha3NamespacedPodGroupError.Create(response, ct);
}
