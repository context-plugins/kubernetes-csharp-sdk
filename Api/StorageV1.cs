using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core;
using Kubernetes.Core.Exceptions;
using Kubernetes.Core.Models;
using Kubernetes.Core.Request;
using Kubernetes.Core.Response;
using Kubernetes.Errors;
using Kubernetes.Models;

namespace Kubernetes.Api;

public sealed class StorageV1
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal StorageV1(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// create a CSIDriver
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csidriver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csidriver> CreateStorageV1Csidriver(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csidriver>(),
            CreateStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a CSINode
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> CreateStorageV1Csinode(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            CreateStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a CSIStorageCapacity
    /// </summary>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsistorageCapacity"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsistorageCapacity> CreateStorageV1NamespacedCsistorageCapacity(string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities"),
            [new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsistorageCapacity>(),
            CreateStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a StorageClass
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1StorageClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1StorageClass> CreateStorageV1StorageClass(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1StorageClass>(),
            CreateStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a VolumeAttachment
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> CreateStorageV1VolumeAttachment(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            CreateStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a VolumeAttributesClass
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttributesClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttributesClass> CreateStorageV1VolumeAttributesClass(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttributesClass>(),
            CreateStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a CSIDriver
    /// </summary>
    /// <param name="name">name of the CSIDriver</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csidriver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csidriver> DeleteStorageV1Csidriver(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csidriver>(),
            DeleteStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> DeleteStorageV1Csinode(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            DeleteStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of CSIDriver
    /// </summary>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CollectionCsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1CollectionCsidriver(string? @continue,
        string? dryRun,
        string? fieldSelector,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        string? labelSelector,
        int? limit,
        bool? orphanDependents,
        string? propagationPolicy,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers"),
            [],
            [new Param("continue", @continue),
                new Param("dryRun", dryRun),
                new Param("fieldSelector", fieldSelector),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1CollectionCsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of CSINode
    /// </summary>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CollectionCsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1CollectionCsinode(string? @continue,
        string? dryRun,
        string? fieldSelector,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        string? labelSelector,
        int? limit,
        bool? orphanDependents,
        string? propagationPolicy,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes"),
            [],
            [new Param("continue", @continue),
                new Param("dryRun", dryRun),
                new Param("fieldSelector", fieldSelector),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1CollectionCsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of CSIStorageCapacity
    /// </summary>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CollectionNamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1CollectionNamespacedCsistorageCapacity(string @namespace,
        string? @continue,
        string? dryRun,
        string? fieldSelector,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        string? labelSelector,
        int? limit,
        bool? orphanDependents,
        string? propagationPolicy,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities"),
            [new TemplateParam("namespace", @namespace)],
            [new Param("continue", @continue),
                new Param("dryRun", dryRun),
                new Param("fieldSelector", fieldSelector),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1CollectionNamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of StorageClass
    /// </summary>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CollectionStorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1CollectionStorageClass(string? @continue,
        string? dryRun,
        string? fieldSelector,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        string? labelSelector,
        int? limit,
        bool? orphanDependents,
        string? propagationPolicy,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses"),
            [],
            [new Param("continue", @continue),
                new Param("dryRun", dryRun),
                new Param("fieldSelector", fieldSelector),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1CollectionStorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of VolumeAttachment
    /// </summary>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CollectionVolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1CollectionVolumeAttachment(string? @continue,
        string? dryRun,
        string? fieldSelector,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        string? labelSelector,
        int? limit,
        bool? orphanDependents,
        string? propagationPolicy,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments"),
            [],
            [new Param("continue", @continue),
                new Param("dryRun", dryRun),
                new Param("fieldSelector", fieldSelector),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1CollectionVolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of VolumeAttributesClass
    /// </summary>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1CollectionVolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1CollectionVolumeAttributesClass(string? @continue,
        string? dryRun,
        string? fieldSelector,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        string? labelSelector,
        int? limit,
        bool? orphanDependents,
        string? propagationPolicy,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses"),
            [],
            [new Param("continue", @continue),
                new Param("dryRun", dryRun),
                new Param("fieldSelector", fieldSelector),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1CollectionVolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a CSIStorageCapacity
    /// </summary>
    /// <param name="name">name of the CSIStorageCapacity</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteStorageV1NamespacedCsistorageCapacity(string name,
        string @namespace,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a StorageClass
    /// </summary>
    /// <param name="name">name of the StorageClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1StorageClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1StorageClass> DeleteStorageV1StorageClass(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1StorageClass>(),
            DeleteStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> DeleteStorageV1VolumeAttachment(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            DeleteStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a VolumeAttributesClass
    /// </summary>
    /// <param name="name">name of the VolumeAttributesClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttributesClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttributesClass> DeleteStorageV1VolumeAttributesClass(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("gracePeriodSeconds", gracePeriodSeconds),
                new Param("ignoreStoreReadErrorWithClusterBreakingPotential", ignoreStoreReadErrorWithClusterBreakingPotential),
                new Param("orphanDependents", orphanDependents),
                new Param("propagationPolicy", propagationPolicy),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttributesClass>(),
            DeleteStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// get available resources
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1ApiresourceList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetStorageV1ApiresourcesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1ApiresourceList> GetStorageV1Apiresources(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1ApiresourceList>(),
            GetStorageV1ApiresourcesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind CSIDriver
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsidriverList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsidriverList> ListStorageV1Csidriver(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch),
                new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsidriverList>(),
            ListStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind CSINode
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsinodeList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsinodeList> ListStorageV1Csinode(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch),
                new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsinodeList>(),
            ListStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind CSIStorageCapacity
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsistorageCapacityList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1CsistorageCapacityForAllNamespacesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsistorageCapacityList> ListStorageV1CsistorageCapacityForAllNamespaces(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csistoragecapacities"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsistorageCapacityList>(),
            ListStorageV1CsistorageCapacityForAllNamespacesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind CSIStorageCapacity
    /// </summary>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsistorageCapacityList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsistorageCapacityList> ListStorageV1NamespacedCsistorageCapacity(string @namespace,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities"),
            [new TemplateParam("namespace", @namespace)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch),
                new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsistorageCapacityList>(),
            ListStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind StorageClass
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1StorageClassList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1StorageClassList> ListStorageV1StorageClass(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch),
                new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1StorageClassList>(),
            ListStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind VolumeAttachment
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachmentList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachmentList> ListStorageV1VolumeAttachment(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch),
                new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachmentList>(),
            ListStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind VolumeAttributesClass
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttributesClassList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttributesClassList> ListStorageV1VolumeAttributesClass(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch),
                new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttributesClassList>(),
            ListStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified CSIDriver
    /// </summary>
    /// <param name="name">name of the CSIDriver</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csidriver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csidriver> PatchStorageV1Csidriver(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csidriver>(),
            PatchStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> PatchStorageV1Csinode(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            PatchStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update status of the specified CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1CsinodeStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> PatchStorageV1CsinodeStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            PatchStorageV1CsinodeStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified CSIStorageCapacity
    /// </summary>
    /// <param name="name">name of the CSIStorageCapacity</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsistorageCapacity"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsistorageCapacity> PatchStorageV1NamespacedCsistorageCapacity(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsistorageCapacity>(),
            PatchStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified StorageClass
    /// </summary>
    /// <param name="name">name of the StorageClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1StorageClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1StorageClass> PatchStorageV1StorageClass(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1StorageClass>(),
            PatchStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> PatchStorageV1VolumeAttachment(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            PatchStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update status of the specified VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1VolumeAttachmentStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> PatchStorageV1VolumeAttachmentStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            PatchStorageV1VolumeAttachmentStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified VolumeAttributesClass
    /// </summary>
    /// <param name="name">name of the VolumeAttributesClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttributesClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttributesClass> PatchStorageV1VolumeAttributesClass(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttributesClass>(),
            PatchStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified CSIDriver
    /// </summary>
    /// <param name="name">name of the CSIDriver</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csidriver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csidriver> ReadStorageV1Csidriver(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csidriver>(),
            ReadStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> ReadStorageV1Csinode(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            ReadStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read status of the specified CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1CsinodeStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> ReadStorageV1CsinodeStatus(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            ReadStorageV1CsinodeStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified CSIStorageCapacity
    /// </summary>
    /// <param name="name">name of the CSIStorageCapacity</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsistorageCapacity"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsistorageCapacity> ReadStorageV1NamespacedCsistorageCapacity(string name,
        string @namespace,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsistorageCapacity>(),
            ReadStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified StorageClass
    /// </summary>
    /// <param name="name">name of the StorageClass</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1StorageClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1StorageClass> ReadStorageV1StorageClass(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1StorageClass>(),
            ReadStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> ReadStorageV1VolumeAttachment(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            ReadStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read status of the specified VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1VolumeAttachmentStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> ReadStorageV1VolumeAttachmentStatus(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            ReadStorageV1VolumeAttachmentStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified VolumeAttributesClass
    /// </summary>
    /// <param name="name">name of the VolumeAttributesClass</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttributesClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttributesClass> ReadStorageV1VolumeAttributesClass(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttributesClass>(),
            ReadStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified CSIDriver
    /// </summary>
    /// <param name="name">name of the CSIDriver</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csidriver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csidriver> ReplaceStorageV1Csidriver(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csidrivers/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csidriver>(),
            ReplaceStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> ReplaceStorageV1Csinode(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            ReplaceStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace status of the specified CSINode
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1Csinode"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1CsinodeStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1Csinode> ReplaceStorageV1CsinodeStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/csinodes/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1Csinode>(),
            ReplaceStorageV1CsinodeStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified CSIStorageCapacity
    /// </summary>
    /// <param name="name">name of the CSIStorageCapacity</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1CsistorageCapacity"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1CsistorageCapacity> ReplaceStorageV1NamespacedCsistorageCapacity(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/namespaces/{namespace}/csistoragecapacities/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1CsistorageCapacity>(),
            ReplaceStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified StorageClass
    /// </summary>
    /// <param name="name">name of the StorageClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1StorageClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1StorageClass> ReplaceStorageV1StorageClass(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/storageclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1StorageClass>(),
            ReplaceStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> ReplaceStorageV1VolumeAttachment(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            ReplaceStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace status of the specified VolumeAttachment
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttachment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1VolumeAttachmentStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttachment> ReplaceStorageV1VolumeAttachmentStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattachments/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttachment>(),
            ReplaceStorageV1VolumeAttachmentStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified VolumeAttributesClass
    /// </summary>
    /// <param name="name">name of the VolumeAttributesClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiStorageV1VolumeAttributesClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiStorageV1VolumeAttributesClass> ReplaceStorageV1VolumeAttributesClass(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/volumeattributesclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiStorageV1VolumeAttributesClass>(),
            ReplaceStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind CSIDriver. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the CSIDriver</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1CsidriverError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1Csidriver(string name,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/csidrivers/{name}"),
            [new TemplateParam("name", name)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1CsidriverErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of CSIDriver. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1CsidriverListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1CsidriverList(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/csidrivers"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1CsidriverListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind CSINode. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the CSINode</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1CsinodeError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1Csinode(string name,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/csinodes/{name}"),
            [new TemplateParam("name", name)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1CsinodeErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of CSINode. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1CsinodeListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1CsinodeList(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/csinodes"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1CsinodeListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of CSIStorageCapacity. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1CsistorageCapacityListForAllNamespacesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1CsistorageCapacityListForAllNamespaces(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/csistoragecapacities"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1CsistorageCapacityListForAllNamespacesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind CSIStorageCapacity. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the CSIStorageCapacity</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1NamespacedCsistorageCapacityError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1NamespacedCsistorageCapacity(string name,
        string @namespace,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/namespaces/{namespace}/csistoragecapacities/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1NamespacedCsistorageCapacityErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of CSIStorageCapacity. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1NamespacedCsistorageCapacityListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1NamespacedCsistorageCapacityList(string @namespace,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/namespaces/{namespace}/csistoragecapacities"),
            [new TemplateParam("namespace", @namespace)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1NamespacedCsistorageCapacityListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind StorageClass. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the StorageClass</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1StorageClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1StorageClass(string name,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/storageclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1StorageClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of StorageClass. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1StorageClassListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1StorageClassList(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/storageclasses"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1StorageClassListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind VolumeAttachment. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the VolumeAttachment</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1VolumeAttachmentError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1VolumeAttachment(string name,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/volumeattachments/{name}"),
            [new TemplateParam("name", name)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1VolumeAttachmentErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of VolumeAttachment. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1VolumeAttachmentListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1VolumeAttachmentList(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/volumeattachments"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1VolumeAttachmentListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind VolumeAttributesClass. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the VolumeAttributesClass</param>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1VolumeAttributesClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1VolumeAttributesClass(string name,
        bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/volumeattributesclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1VolumeAttributesClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of VolumeAttributesClass. deprecated: use the 'watch' parameter with a list operation instead.
    /// </summary>
    /// <param name="allowWatchBookmarks">allowWatchBookmarks requests watch events with type "BOOKMARK". Servers that do not implement bookmarks may ignore this flag and bookmarks are sent at the server's discretion. Clients should not assume bookmarks are returned at any specific interval, nor may they assume the server will send any BOOKMARK event during a session. If this is not a watch, this field is ignored.</param>
    /// <param name="@continue">The continue option should be set when retrieving more results from the server. Since this value is server defined, clients may only use the continue value from a previous query result with identical query parameters (except for the value of continue) and the server may reject a continue value it does not recognize. If the specified continue value is no longer valid whether due to expiration (generally five to fifteen minutes) or a configuration change on the server, the server will respond with a 410 ResourceExpired error together with a continue token. If the client needs a consistent list, it must restart their list without the continue field. Otherwise, the client may send another list request with the token received with the 410 error, the server will respond with a list starting from the next key, but from the latest snapshot, which is inconsistent from the previous list results - objects that are created, modified, or deleted after the first list request will be included in the response, as long as their keys are after the "next key".  This field is not supported when watch is true. Clients may start a watch from the last resourceVersion value returned by the server and not miss any modifications.</param>
    /// <param name="fieldSelector">A selector to restrict the list of returned objects by their fields. Defaults to everything.</param>
    /// <param name="labelSelector">A selector to restrict the list of returned objects by their labels. Defaults to everything.</param>
    /// <param name="limit">limit is a maximum number of responses to return for a list call. If more items exist, the server will set the <c>continue</c> field on the list metadata to a value that can be used with the same initial query to retrieve the next set of results. Setting a limit may return fewer than the requested amount of items (up to zero items) in the event all requested objects are filtered out and clients should only use the presence of the continue field to determine whether more results are available. Servers may choose not to support the limit argument and will return all of the available results. If limit is specified and the continue field is empty, clients may assume that no more results are available. This field is not supported if watch is true.  The server guarantees that the objects returned when using continue will be identical to issuing a single list call without a limit - that is, no objects created, modified, or deleted after the first request is issued will be included in any subsequent continued requests. This is sometimes referred to as a consistent snapshot, and ensures that a client that is using limit to receive smaller chunks of a very large result can ensure they see all possible objects. If objects are updated during a chunked list the version of the object that was present at the time the first list result was calculated is returned.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="resourceVersion">resourceVersion sets a constraint on what resource versions a request may be served from. See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="resourceVersionMatch">resourceVersionMatch determines how resourceVersion is applied to list calls. It is highly recommended that resourceVersionMatch be set for list calls where resourceVersion is set See https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions for details.  Defaults to unset</param>
    /// <param name="sendInitialEvents"><c>sendInitialEvents=true</c> may be set together with <c>watch=true</c>. In that case, the watch stream will begin with synthetic events to produce the current state of objects in the collection. Once all such events have been sent, a synthetic "Bookmark" event  will be sent. The bookmark will report the ResourceVersion (RV) corresponding to the set of objects, and be marked with <c>"k8s.io/initial-events-end": "true"</c> annotation. Afterwards, the watch stream will proceed as usual, sending watch events corresponding to changes (subsequent to the RV) to objects watched.  When <c>sendInitialEvents</c> option is set, we require <c>resourceVersionMatch</c> option to also be set. The semantic of the watch request is as following: - <c>resourceVersionMatch</c> = NotOlderThan   is interpreted as "data at least as new as the provided <c>resourceVersion</c>"   and the bookmark event is send when the state is synced   to a <c>resourceVersion</c> at least as fresh as the one provided by the ListOptions.   If <c>resourceVersion</c> is unset, this is interpreted as "consistent read" and the   bookmark event is send when the state is synced at least to the moment   when request started being processed. - <c>resourceVersionMatch</c> set to any other value or unset   Invalid error is returned.  Defaults to true if <c>resourceVersion=""</c> or <c>resourceVersion="0"</c> (for backward compatibility reasons) and to false otherwise.</param>
    /// <param name="shardSelector">shardSelector restricts the list of returned objects using a CEL-based shard selector expression. The format uses the shardRange() function combined with || (logical OR) to specify one or more hash ranges:    shardRange(object.metadata.uid, '0x0', '0x8000000000000000')   shardRange(object.metadata.uid, '0x0', '0x8000000000000000') || shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')  Field paths use CEL-style object-rooted syntax (e.g. "object.metadata.uid"), NOT the fieldSelector format ("metadata.uid"). Currently supported paths:   - object.metadata.uid   - object.metadata.namespace  hexStart and hexEnd are single-quoted CEL string literals with a '0x' prefix, defining the inclusive lower and exclusive upper bounds over the 64-bit FNV-1a hash space. The full range is [0x0, 0x10000000000000000), where the exclusive upper bound equals 2^64.  Examples:   2-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x8000000000000000')     shard 1: shardRange(object.metadata.uid, '0x8000000000000000', '0x10000000000000000')   4-shard split:     shard 0: shardRange(object.metadata.uid, '0x0000000000000000', '0x4000000000000000')     shard 1: shardRange(object.metadata.uid, '0x4000000000000000', '0x8000000000000000')     shard 2: shardRange(object.metadata.uid, '0x8000000000000000', '0xc000000000000000')     shard 3: shardRange(object.metadata.uid, '0xc000000000000000', '0x10000000000000000')  This is an alpha field and requires enabling the ShardedListAndWatch feature gate.</param>
    /// <param name="timeoutSeconds">Timeout for the list/watch call. This limits the duration of the call, regardless of any activity or inactivity.</param>
    /// <param name="watch">Watch for changes to the described resources and return them as a stream of add, update, and remove notifications. Specify resourceVersion.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1WatchEvent"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchStorageV1VolumeAttributesClassListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchStorageV1VolumeAttributesClassList(bool? allowWatchBookmarks,
        string? @continue,
        string? fieldSelector,
        string? labelSelector,
        int? limit,
        string? pretty,
        string? resourceVersion,
        string? resourceVersionMatch,
        bool? sendInitialEvents,
        string? shardSelector,
        int? timeoutSeconds,
        bool? watch,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/storage.k8s.io/v1/watch/volumeattributesclasses"),
            [],
            [new Param("allowWatchBookmarks", allowWatchBookmarks),
                new Param("continue", @continue),
                new Param("fieldSelector", fieldSelector),
                new Param("labelSelector", labelSelector),
                new Param("limit", limit),
                new Param("pretty", pretty),
                new Param("resourceVersion", resourceVersion),
                new Param("resourceVersionMatch", resourceVersionMatch),
                new Param("sendInitialEvents", sendInitialEvents),
                new Param("shardSelector", shardSelector),
                new Param("timeoutSeconds", timeoutSeconds),
                new Param("watch", watch)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1WatchEvent>(),
            WatchStorageV1VolumeAttributesClassListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);
}
