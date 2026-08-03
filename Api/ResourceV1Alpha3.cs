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

public sealed class ResourceV1Alpha3
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ResourceV1Alpha3(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// create a DeviceTaintRule
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> CreateResourceV1Alpha3DeviceTaintRule(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            CreateResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// create a ResourcePoolStatusRequest
    /// </summary>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> CreateResourceV1Alpha3ResourcePoolStatusRequest(string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests"),
            [],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            CreateResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1Alpha3CollectionDeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1Alpha3CollectionDeviceTaintRule(string? @continue,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules"),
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
            DeleteResourceV1Alpha3CollectionDeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete collection of ResourcePoolStatusRequest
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
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1Status> DeleteResourceV1Alpha3CollectionResourcePoolStatusRequest(string? @continue,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests"),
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
            DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> DeleteResourceV1Alpha3DeviceTaintRule(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}"),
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
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            DeleteResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// delete a ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="gracePeriodSeconds">The duration in seconds before the object should be deleted. Value must be non-negative integer. The value zero indicates delete immediately. If this value is nil, the default grace period for the specified type will be used. Defaults to a per object value if not specified. zero means delete immediately.</param>
    /// <param name="ignoreStoreReadErrorWithClusterBreakingPotential">if set to true, it will trigger an unsafe deletion of the resource in case the normal deletion flow fails with a corrupt object error. A resource is considered corrupt if it can not be retrieved from the underlying storage successfully because of a) its data can not be transformed e.g. decryption failure, or b) it fails to decode into an object. NOTE: unsafe deletion ignores finalizer constraints, skips precondition checks, and removes the object from the storage. WARNING: This may potentially break the cluster if the workload associated with the resource being unsafe-deleted relies on normal deletion flow. Use only if you REALLY know what you are doing. The default value is false, and the user must opt in to enable it</param>
    /// <param name="orphanDependents">Deprecated: please use the PropagationPolicy, this field will be deprecated in 1.7. Should the dependent objects be orphaned. If true/false, the "orphan" finalizer will be added to/removed from the object's finalizers list. Either this field or PropagationPolicy may be set, but not both.</param>
    /// <param name="propagationPolicy">Whether and how garbage collection will be performed. Either this field or OrphanDependents may be set, but not both. The default policy is decided by the existing finalizer set in the metadata.finalizers and the resource-specific default policy. Acceptable values are: 'Orphan' - orphan the dependents; 'Background' - allow the garbage collector to delete the dependents in the background; 'Foreground' - a cascading policy that deletes all dependents in the foreground.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> DeleteResourceV1Alpha3ResourcePoolStatusRequest(string name,
        string? dryRun,
        int? gracePeriodSeconds,
        bool? ignoreStoreReadErrorWithClusterBreakingPotential,
        bool? orphanDependents,
        string? propagationPolicy,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}"),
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
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            DeleteResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// get available resources
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1ApiresourceList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetResourceV1Alpha3ApiresourcesError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1ApiresourceList> GetResourceV1Alpha3Apiresources(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1ApiresourceList>(),
            GetResourceV1Alpha3ApiresourcesErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRuleList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRuleList> ListResourceV1Alpha3DeviceTaintRule(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules"),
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
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRuleList>(),
            ListResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// list or watch objects of kind ResourcePoolStatusRequest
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestList> ListResourceV1Alpha3ResourcePoolStatusRequest(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests"),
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
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestList>(),
            ListResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> PatchResourceV1Alpha3DeviceTaintRule(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            PatchResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1Alpha3DeviceTaintRuleStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> PatchResourceV1Alpha3DeviceTaintRuleStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            PatchResourceV1Alpha3DeviceTaintRuleStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update the specified ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> PatchResourceV1Alpha3ResourcePoolStatusRequest(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            PatchResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// partially update status of the specified ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint. This field is required for apply requests (application/apply-patch) but optional for non-apply patch types (JsonPatch, MergePatch, StrategicMergePatch).</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="force">Force is going to "force" Apply requests. It means user will re-acquire conflicting fields owned by other people. Force flag must be unset for non-apply patch requests.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PatchResourceV1Alpha3ResourcePoolStatusRequestStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> PatchResourceV1Alpha3ResourcePoolStatusRequestStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        bool? force,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("force", force),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            PatchResourceV1Alpha3ResourcePoolStatusRequestStatusErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> ReadResourceV1Alpha3DeviceTaintRule(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            ReadResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1Alpha3DeviceTaintRuleStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> ReadResourceV1Alpha3DeviceTaintRuleStatus(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            ReadResourceV1Alpha3DeviceTaintRuleStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read the specified ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> ReadResourceV1Alpha3ResourcePoolStatusRequest(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            ReadResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// read status of the specified ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReadResourceV1Alpha3ResourcePoolStatusRequestStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> ReadResourceV1Alpha3ResourcePoolStatusRequestStatus(string name,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("pretty", pretty)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            ReadResourceV1Alpha3ResourcePoolStatusRequestStatusErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> ReplaceResourceV1Alpha3DeviceTaintRule(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            ReplaceResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3DeviceTaintRule"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1Alpha3DeviceTaintRuleStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3DeviceTaintRule> ReplaceResourceV1Alpha3DeviceTaintRuleStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/devicetaintrules/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3DeviceTaintRule>(),
            ReplaceResourceV1Alpha3DeviceTaintRuleStatusErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace the specified ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> ReplaceResourceV1Alpha3ResourcePoolStatusRequest(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            ReplaceResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// replace status of the specified ResourcePoolStatusRequest
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
    /// <param name="dryRun">When present, indicates that modifications should not be persisted. An invalid or unrecognized dryRun directive will result in an error response and no further processing of the request. Valid values are: - All: all dry run stages will be processed</param>
    /// <param name="fieldManager">fieldManager is a name associated with the actor or entity that is making these changes. The value must be less than or 128 characters long, and only contain printable characters, as defined by https://golang.org/pkg/unicode/#IsPrint.</param>
    /// <param name="fieldValidation">fieldValidation instructs the server on how to handle objects in the request (POST/PUT/PATCH) containing unknown or duplicate fields. Valid values are: - Ignore: This will ignore any unknown fields that are silently dropped from the object, and will ignore all but the last duplicate field that the decoder encounters. This is the default behavior prior to v1.23. - Warn: This will send a warning via the standard warning response header for each unknown field that is dropped from the object, and for each duplicate field that is encountered. The request will still succeed if there are no other errors, and will only persist the last of any duplicate fields. This is the default in v1.23+ - Strict: This will fail the request with a BadRequest error if any unknown fields would be dropped from the object, or if any duplicate fields are present. The error returned from the server will contain all unknown and duplicate fields encountered.</param>
    /// <param name="pretty">If 'true', then the output is pretty printed. Defaults to 'false' unless the user-agent indicates a browser or command-line HTTP tool (curl and wget).</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError"/> when the server returns an error response.</exception>
    public Task<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest> ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatus(string name,
        string? dryRun,
        string? fieldManager,
        string? fieldValidation,
        string? pretty,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/resourcepoolstatusrequests/{name}/status"),
            [new TemplateParam("name", name)],
            [new Param("dryRun", dryRun),
                new Param("fieldManager", fieldManager),
                new Param("fieldValidation", fieldValidation),
                new Param("pretty", pretty)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest>(),
            ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1Alpha3DeviceTaintRuleError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1Alpha3DeviceTaintRule(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/watch/devicetaintrules/{name}"),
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
            WatchResourceV1Alpha3DeviceTaintRuleErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1Alpha3DeviceTaintRuleListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1Alpha3DeviceTaintRuleList(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/watch/devicetaintrules"),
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
            WatchResourceV1Alpha3DeviceTaintRuleListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch changes to an object of kind ResourcePoolStatusRequest. deprecated: use the 'watch' parameter with a list operation instead, filtered to a single item with the 'fieldSelector' parameter.
    /// </summary>
    /// <param name="name">name of the ResourcePoolStatusRequest</param>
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1Alpha3ResourcePoolStatusRequestError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1Alpha3ResourcePoolStatusRequest(string name,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/watch/resourcepoolstatusrequests/{name}"),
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
            WatchResourceV1Alpha3ResourcePoolStatusRequestErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);

    /// <summary>
    /// watch individual changes to a list of ResourcePoolStatusRequest. deprecated: use the 'watch' parameter with a list operation instead.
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
    /// <exception cref="SdkException{TResult}"> of <see cref="WatchResourceV1Alpha3ResourcePoolStatusRequestListError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1WatchEvent> WatchResourceV1Alpha3ResourcePoolStatusRequestList(bool? allowWatchBookmarks,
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
        _rawClient.Execute(_server.Default("/apis/resource.k8s.io/v1alpha3/watch/resourcepoolstatusrequests"),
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
            WatchResourceV1Alpha3ResourcePoolStatusRequestListErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);
}
