using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceInternalApiserverV1Alpha1StorageVersionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceInternalApiserverV1Alpha1StorageVersionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceInternalApiserverV1Alpha1StorageVersionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceInternalApiserverV1Alpha1StorageVersionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceInternalApiserverV1Alpha1StorageVersionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceInternalApiserverV1Alpha1StorageVersionStatusErrorResponse : IErrorResponse<ReplaceInternalApiserverV1Alpha1StorageVersionStatusError>
{
    public static ReplaceInternalApiserverV1Alpha1StorageVersionStatusErrorResponse Instance { get; } = new();

    private ReplaceInternalApiserverV1Alpha1StorageVersionStatusErrorResponse()
    {
    }

    public Task<ReplaceInternalApiserverV1Alpha1StorageVersionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceInternalApiserverV1Alpha1StorageVersionStatusError.Create(response, ct);
}
