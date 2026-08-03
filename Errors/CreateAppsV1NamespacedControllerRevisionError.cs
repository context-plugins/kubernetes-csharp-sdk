using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAppsV1NamespacedControllerRevisionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAppsV1NamespacedControllerRevisionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAppsV1NamespacedControllerRevisionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAppsV1NamespacedControllerRevisionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAppsV1NamespacedControllerRevisionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAppsV1NamespacedControllerRevisionErrorResponse : IErrorResponse<CreateAppsV1NamespacedControllerRevisionError>
{
    public static CreateAppsV1NamespacedControllerRevisionErrorResponse Instance { get; } = new();

    private CreateAppsV1NamespacedControllerRevisionErrorResponse()
    {
    }

    public Task<CreateAppsV1NamespacedControllerRevisionError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateAppsV1NamespacedControllerRevisionError.Create(response, ct);
}
