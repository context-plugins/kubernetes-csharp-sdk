using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1NamespacedControllerRevisionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1NamespacedControllerRevisionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1NamespacedControllerRevisionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1NamespacedControllerRevisionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1NamespacedControllerRevisionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1NamespacedControllerRevisionErrorResponse : IErrorResponse<DeleteAppsV1NamespacedControllerRevisionError>
{
    public static DeleteAppsV1NamespacedControllerRevisionErrorResponse Instance { get; } = new();

    private DeleteAppsV1NamespacedControllerRevisionErrorResponse()
    {
    }

    public Task<DeleteAppsV1NamespacedControllerRevisionError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteAppsV1NamespacedControllerRevisionError.Create(response, ct);
}
