using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchInternalApiserverV1Alpha1StorageVersionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchInternalApiserverV1Alpha1StorageVersionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchInternalApiserverV1Alpha1StorageVersionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchInternalApiserverV1Alpha1StorageVersionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchInternalApiserverV1Alpha1StorageVersionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchInternalApiserverV1Alpha1StorageVersionStatusErrorResponse : IErrorResponse<PatchInternalApiserverV1Alpha1StorageVersionStatusError>
{
    public static PatchInternalApiserverV1Alpha1StorageVersionStatusErrorResponse Instance { get; } = new();

    private PatchInternalApiserverV1Alpha1StorageVersionStatusErrorResponse()
    {
    }

    public Task<PatchInternalApiserverV1Alpha1StorageVersionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchInternalApiserverV1Alpha1StorageVersionStatusError.Create(response, ct);
}
