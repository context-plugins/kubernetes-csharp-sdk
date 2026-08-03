using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAppsV1NamespacedStatefulSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAppsV1NamespacedStatefulSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAppsV1NamespacedStatefulSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAppsV1NamespacedStatefulSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAppsV1NamespacedStatefulSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAppsV1NamespacedStatefulSetErrorResponse : IErrorResponse<CreateAppsV1NamespacedStatefulSetError>
{
    public static CreateAppsV1NamespacedStatefulSetErrorResponse Instance { get; } = new();

    private CreateAppsV1NamespacedStatefulSetErrorResponse()
    {
    }

    public Task<CreateAppsV1NamespacedStatefulSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateAppsV1NamespacedStatefulSetError.Create(response, ct);
}
