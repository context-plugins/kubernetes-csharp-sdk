using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetPolicyV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetPolicyV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetPolicyV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetPolicyV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetPolicyV1ApiresourcesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetPolicyV1ApiresourcesErrorResponse : IErrorResponse<GetPolicyV1ApiresourcesError>
{
    public static GetPolicyV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetPolicyV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetPolicyV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetPolicyV1ApiresourcesError.Create(response, ct);
}
