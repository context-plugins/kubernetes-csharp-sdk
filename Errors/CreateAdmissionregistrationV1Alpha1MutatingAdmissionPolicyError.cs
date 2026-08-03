using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyErrorResponse : IErrorResponse<CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError>
{
    public static CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyErrorResponse Instance { get; } = new();

    private CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyErrorResponse()
    {
    }

    public Task<CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CreateAdmissionregistrationV1Alpha1MutatingAdmissionPolicyError.Create(response, ct);
}
