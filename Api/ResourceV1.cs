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

public sealed class ResourceV1
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ResourceV1(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// create a DeviceClass
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceClass> CreateResourceV1DeviceClass(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceClass>(),
            CreateResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a DeviceTaintRule
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> CreateResourceV1DeviceTaintRule(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            CreateResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a ResourceClaim
    /// </summary>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> CreateResourceV1NamespacedResourceClaim(string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims"),
            [new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            CreateResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a ResourceClaimTemplate
    /// </summary>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplate> CreateResourceV1NamespacedResourceClaimTemplate(string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates"),
            [new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplate>(),
            CreateResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a ResourceSlice
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceSlice"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceSlice> CreateResourceV1ResourceSlice(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceSlice>(),
            CreateResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of DeviceClass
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1CollectionDeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1CollectionDeviceClass(string? @continue,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses"),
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
            DeleteResourceV1CollectionDeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of DeviceTaintRule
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1CollectionDeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1CollectionDeviceTaintRule(string? @continue,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules"),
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
            DeleteResourceV1CollectionDeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of ResourceClaim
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1CollectionNamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1CollectionNamespacedResourceClaim(string @namespace,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims"),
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
            DeleteResourceV1CollectionNamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of ResourceClaimTemplate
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1CollectionNamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1CollectionNamespacedResourceClaimTemplate(string @namespace,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates"),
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
            DeleteResourceV1CollectionNamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of ResourceSlice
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1CollectionResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1CollectionResourceSlice(string? @continue,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices"),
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
            DeleteResourceV1CollectionResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a DeviceClass
    /// </summary>
    /// <param name="name">name of the DeviceClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceClass> DeleteResourceV1DeviceClass(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses/{name}"),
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
            JsonResponse.Create<IoK8SApiResourceV1DeviceClass>(),
            DeleteResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1Status"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1DeviceTaintRule(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}"),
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
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1Status>(),
            DeleteResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> DeleteResourceV1NamespacedResourceClaim(string name,
        string @namespace,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            DeleteResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a ResourceClaimTemplate
    /// </summary>
    /// <param name="name">name of the ResourceClaimTemplate</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplate> DeleteResourceV1NamespacedResourceClaimTemplate(string name,
        string @namespace,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates/{name}"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplate>(),
            DeleteResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a ResourceSlice
    /// </summary>
    /// <param name="name">name of the ResourceSlice</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceSlice"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceSlice> DeleteResourceV1ResourceSlice(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices/{name}"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceSlice>(),
            DeleteResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// get available resources
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1ApiresourceList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetResourceV1ApiresourcesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1ApiresourceList> GetResourceV1Apiresources(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1ApiresourceList>(),
            GetResourceV1ApiresourcesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind DeviceClass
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceClassList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceClassList> ListResourceV1DeviceClass(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses"),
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
            JsonResponse.Create<IoK8SApiResourceV1DeviceClassList>(),
            ListResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind DeviceTaintRule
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRuleList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRuleList> ListResourceV1DeviceTaintRule(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules"),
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
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRuleList>(),
            ListResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind ResourceClaim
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimList> ListResourceV1NamespacedResourceClaim(string @namespace,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimList>(),
            ListResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind ResourceClaimTemplate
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplateList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplateList> ListResourceV1NamespacedResourceClaimTemplate(string @namespace,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplateList>(),
            ListResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind ResourceClaim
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1ResourceClaimForAllNamespacesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimList> ListResourceV1ResourceClaimForAllNamespaces(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceclaims"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimList>(),
            ListResourceV1ResourceClaimForAllNamespacesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind ResourceClaimTemplate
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplateList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1ResourceClaimTemplateForAllNamespacesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplateList> ListResourceV1ResourceClaimTemplateForAllNamespaces(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceclaimtemplates"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplateList>(),
            ListResourceV1ResourceClaimTemplateForAllNamespacesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind ResourceSlice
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceSliceList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceSliceList> ListResourceV1ResourceSlice(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices"),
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
            JsonResponse.Create<IoK8SApiResourceV1ResourceSliceList>(),
            ListResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified DeviceClass
    /// </summary>
    /// <param name="name">name of the DeviceClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceClass> PatchResourceV1DeviceClass(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceClass>(),
            PatchResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> PatchResourceV1DeviceTaintRule(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            PatchResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update status of the specified DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1DeviceTaintRuleStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> PatchResourceV1DeviceTaintRuleStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            PatchResourceV1DeviceTaintRuleStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> PatchResourceV1NamespacedResourceClaim(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            PatchResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update status of the specified ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1NamespacedResourceClaimStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> PatchResourceV1NamespacedResourceClaimStatus(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}/status"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            PatchResourceV1NamespacedResourceClaimStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified ResourceClaimTemplate
    /// </summary>
    /// <param name="name">name of the ResourceClaimTemplate</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplate> PatchResourceV1NamespacedResourceClaimTemplate(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplate>(),
            PatchResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified ResourceSlice
    /// </summary>
    /// <param name="name">name of the ResourceSlice</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceSlice"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceSlice> PatchResourceV1ResourceSlice(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceSlice>(),
            PatchResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified DeviceClass
    /// </summary>
    /// <param name="name">name of the DeviceClass</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceClass> ReadResourceV1DeviceClass(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceClass>(),
            ReadResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> ReadResourceV1DeviceTaintRule(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            ReadResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read status of the specified DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1DeviceTaintRuleStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> ReadResourceV1DeviceTaintRuleStatus(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            ReadResourceV1DeviceTaintRuleStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> ReadResourceV1NamespacedResourceClaim(string name,
        string @namespace,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            ReadResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read status of the specified ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1NamespacedResourceClaimStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> ReadResourceV1NamespacedResourceClaimStatus(string name,
        string @namespace,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}/status"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            ReadResourceV1NamespacedResourceClaimStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified ResourceClaimTemplate
    /// </summary>
    /// <param name="name">name of the ResourceClaimTemplate</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplate> ReadResourceV1NamespacedResourceClaimTemplate(string name,
        string @namespace,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplate>(),
            ReadResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified ResourceSlice
    /// </summary>
    /// <param name="name">name of the ResourceSlice</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceSlice"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceSlice> ReadResourceV1ResourceSlice(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceSlice>(),
            ReadResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified DeviceClass
    /// </summary>
    /// <param name="name">name of the DeviceClass</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceClass"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceClass> ReplaceResourceV1DeviceClass(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/deviceclasses/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceClass>(),
            ReplaceResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> ReplaceResourceV1DeviceTaintRule(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            ReplaceResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace status of the specified DeviceTaintRule
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1DeviceTaintRuleStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1DeviceTaintRule> ReplaceResourceV1DeviceTaintRuleStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/devicetaintrules/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1DeviceTaintRule>(),
            ReplaceResourceV1DeviceTaintRuleStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> ReplaceResourceV1NamespacedResourceClaim(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            ReplaceResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace status of the specified ResourceClaim
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaim"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1NamespacedResourceClaimStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaim> ReplaceResourceV1NamespacedResourceClaimStatus(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaims/{name}/status"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaim>(),
            ReplaceResourceV1NamespacedResourceClaimStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified ResourceClaimTemplate
    /// </summary>
    /// <param name="name">name of the ResourceClaimTemplate</param>
    /// <param name="@namespace">object name and auth scope, such as for teams and projects</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceClaimTemplate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceClaimTemplate> ReplaceResourceV1NamespacedResourceClaimTemplate(string name,
        string @namespace,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/namespaces/{namespace}/resourceclaimtemplates/{name}"),
            [new TemplateParam("name", name), new TemplateParam("namespace", @namespace)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceClaimTemplate>(),
            ReplaceResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified ResourceSlice
    /// </summary>
    /// <param name="name">name of the ResourceSlice</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1ResourceSlice"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1ResourceSlice> ReplaceResourceV1ResourceSlice(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/resourceslices/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1ResourceSlice>(),
            ReplaceResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind DeviceClass. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the DeviceClass</param>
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1DeviceClassError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1DeviceClass(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/deviceclasses/{name}"),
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
            WatchResourceV1DeviceClassErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of DeviceClass. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1DeviceClassListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1DeviceClassList(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/deviceclasses"),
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
            WatchResourceV1DeviceClassListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind DeviceTaintRule. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the DeviceTaintRule</param>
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1DeviceTaintRule(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/devicetaintrules/{name}"),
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
            WatchResourceV1DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of DeviceTaintRule. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1DeviceTaintRuleListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1DeviceTaintRuleList(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/devicetaintrules"),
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
            WatchResourceV1DeviceTaintRuleListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind ResourceClaim. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the ResourceClaim</param>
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1NamespacedResourceClaimError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1NamespacedResourceClaim(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/namespaces/{namespace}/resourceclaims/{name}"),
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
            WatchResourceV1NamespacedResourceClaimErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of ResourceClaim. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1NamespacedResourceClaimListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1NamespacedResourceClaimList(string @namespace,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/namespaces/{namespace}/resourceclaims"),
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
            WatchResourceV1NamespacedResourceClaimListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind ResourceClaimTemplate. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the ResourceClaimTemplate</param>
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1NamespacedResourceClaimTemplateError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1NamespacedResourceClaimTemplate(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/namespaces/{namespace}/resourceclaimtemplates/{name}"),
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
            WatchResourceV1NamespacedResourceClaimTemplateErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of ResourceClaimTemplate. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1NamespacedResourceClaimTemplateListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1NamespacedResourceClaimTemplateList(string @namespace,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/namespaces/{namespace}/resourceclaimtemplates"),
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
            WatchResourceV1NamespacedResourceClaimTemplateListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of ResourceClaim. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1ResourceClaimListForAllNamespacesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1ResourceClaimListForAllNamespaces(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/resourceclaims"),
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
            WatchResourceV1ResourceClaimListForAllNamespacesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of ResourceClaimTemplate. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1ResourceClaimTemplateListForAllNamespacesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1ResourceClaimTemplateListForAllNamespaces(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/resourceclaimtemplates"),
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
            WatchResourceV1ResourceClaimTemplateListForAllNamespacesErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind ResourceSlice. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the ResourceSlice</param>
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1ResourceSliceError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1ResourceSlice(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/resourceslices/{name}"),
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
            WatchResourceV1ResourceSliceErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of ResourceSlice. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1ResourceSliceListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1ResourceSliceList(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1/watch/resourceslices"),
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
            WatchResourceV1ResourceSliceListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);
}
