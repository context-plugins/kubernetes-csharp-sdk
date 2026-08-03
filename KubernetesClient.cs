using System.Net.Http;
using Kubernetes.Api;
using Kubernetes.Core;
using Kubernetes.Core.Logging;
using Kubernetes.Core.Models;

namespace Kubernetes;

public sealed class KubernetesClient
{
    public KubernetesClient(HttpClient httpClient, KubernetesClientOptions options)
    {
        var server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory =
            new HeadersFactory([new HeaderParam("User-Agent", "KubernetesClient/unversioned CSharp"),
                    new HeaderParam("X-APIMatic-Lang", "CSharp"),
                    new HeaderParam("X-APIMatic-Package-Version", "unversioned"),
                    new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
                    new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
                    new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime)]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry);
        var httpLogger = new HttpLogger(options.Logging, "KubernetesClient");
        var rawClient =
            new RawClient(httpClient, urlFactory, httpStatusPolicy, headersFactory, resiliencePipelineFactory, httpLogger);
        var auth = new AuthSchemes(options);
        WellKnown = new WellKnown(rawClient, server, auth);
        Admissionregistration = new Admissionregistration(rawClient, server, auth);
        AdmissionregistrationV1 = new AdmissionregistrationV1(rawClient, server, auth);
        AdmissionregistrationV1Alpha1 = new AdmissionregistrationV1Alpha1(rawClient, server, auth);
        AdmissionregistrationV1Beta1 = new AdmissionregistrationV1Beta1(rawClient, server, auth);
        Apiextensions = new Apiextensions(rawClient, server, auth);
        ApiextensionsV1 = new ApiextensionsV1(rawClient, server, auth);
        Apiregistration = new Apiregistration(rawClient, server, auth);
        ApiregistrationV1 = new ApiregistrationV1(rawClient, server, auth);
        Apis = new Apis(rawClient, server, auth);
        Apps = new Apps(rawClient, server, auth);
        AppsV1 = new AppsV1(rawClient, server, auth);
        AuthenticationApi = new AuthenticationApi(rawClient, server, auth);
        AuthenticationV1 = new AuthenticationV1(rawClient, server, auth);
        Authorization = new Authorization(rawClient, server, auth);
        AuthorizationV1 = new AuthorizationV1(rawClient, server, auth);
        Autoscaling = new Autoscaling(rawClient, server, auth);
        AutoscalingV1 = new AutoscalingV1(rawClient, server, auth);
        AutoscalingV2 = new AutoscalingV2(rawClient, server, auth);
        Batch = new Batch(rawClient, server, auth);
        BatchV1 = new BatchV1(rawClient, server, auth);
        Certificates = new Certificates(rawClient, server, auth);
        CertificatesV1 = new CertificatesV1(rawClient, server, auth);
        CertificatesV1Beta1 = new CertificatesV1Beta1(rawClient, server, auth);
        Coordination = new Coordination(rawClient, server, auth);
        CoordinationV1 = new CoordinationV1(rawClient, server, auth);
        CoordinationV1Alpha2 = new CoordinationV1Alpha2(rawClient, server, auth);
        CoordinationV1Beta1 = new CoordinationV1Beta1(rawClient, server, auth);
        CoreApi = new CoreApi(rawClient, server, auth);
        CoreV1 = new CoreV1(rawClient, server, auth);
        Discovery = new Discovery(rawClient, server, auth);
        DiscoveryV1 = new DiscoveryV1(rawClient, server, auth);
        Events = new Events(rawClient, server, auth);
        EventsV1 = new EventsV1(rawClient, server, auth);
        FlowcontrolApiserver = new FlowcontrolApiserver(rawClient, server, auth);
        FlowcontrolApiserverV1 = new FlowcontrolApiserverV1(rawClient, server, auth);
        InternalApiserver = new InternalApiserver(rawClient, server, auth);
        InternalApiserverV1Alpha1 = new InternalApiserverV1Alpha1(rawClient, server, auth);
        Lifecycle = new Lifecycle(rawClient, server, auth);
        LifecycleV1Alpha1 = new LifecycleV1Alpha1(rawClient, server, auth);
        Logs = new Logs(rawClient, server, auth);
        Networking = new Networking(rawClient, server, auth);
        NetworkingV1 = new NetworkingV1(rawClient, server, auth);
        Node = new Node(rawClient, server, auth);
        NodeV1 = new NodeV1(rawClient, server, auth);
        Openid = new Openid(rawClient, server, auth);
        Policy = new Policy(rawClient, server, auth);
        PolicyV1 = new PolicyV1(rawClient, server, auth);
        RbacAuthorization = new RbacAuthorization(rawClient, server, auth);
        RbacAuthorizationV1 = new RbacAuthorizationV1(rawClient, server, auth);
        Resource = new Resource(rawClient, server, auth);
        ResourceV1 = new ResourceV1(rawClient, server, auth);
        ResourceV1Alpha3 = new ResourceV1Alpha3(rawClient, server, auth);
        ResourceV1Beta1 = new ResourceV1Beta1(rawClient, server, auth);
        ResourceV1Beta2 = new ResourceV1Beta2(rawClient, server, auth);
        Scheduling = new Scheduling(rawClient, server, auth);
        SchedulingV1 = new SchedulingV1(rawClient, server, auth);
        SchedulingV1Alpha3 = new SchedulingV1Alpha3(rawClient, server, auth);
        SchedulingV1Beta1 = new SchedulingV1Beta1(rawClient, server, auth);
        Storage = new Storage(rawClient, server, auth);
        StorageV1 = new StorageV1(rawClient, server, auth);
        Storagemigration = new Storagemigration(rawClient, server, auth);
        StoragemigrationV1 = new StoragemigrationV1(rawClient, server, auth);
        StoragemigrationV1Beta1 = new StoragemigrationV1Beta1(rawClient, server, auth);
        VersionApi = new VersionApi(rawClient, server, auth);
    }

    public WellKnown WellKnown { get; }

    public Admissionregistration Admissionregistration { get; }

    public AdmissionregistrationV1 AdmissionregistrationV1 { get; }

    public AdmissionregistrationV1Alpha1 AdmissionregistrationV1Alpha1 { get; }

    public AdmissionregistrationV1Beta1 AdmissionregistrationV1Beta1 { get; }

    public Apiextensions Apiextensions { get; }

    public ApiextensionsV1 ApiextensionsV1 { get; }

    public Apiregistration Apiregistration { get; }

    public ApiregistrationV1 ApiregistrationV1 { get; }

    public Apis Apis { get; }

    public Apps Apps { get; }

    public AppsV1 AppsV1 { get; }

    public AuthenticationApi AuthenticationApi { get; }

    public AuthenticationV1 AuthenticationV1 { get; }

    public Authorization Authorization { get; }

    public AuthorizationV1 AuthorizationV1 { get; }

    public Autoscaling Autoscaling { get; }

    public AutoscalingV1 AutoscalingV1 { get; }

    public AutoscalingV2 AutoscalingV2 { get; }

    public Batch Batch { get; }

    public BatchV1 BatchV1 { get; }

    public Certificates Certificates { get; }

    public CertificatesV1 CertificatesV1 { get; }

    public CertificatesV1Beta1 CertificatesV1Beta1 { get; }

    public Coordination Coordination { get; }

    public CoordinationV1 CoordinationV1 { get; }

    public CoordinationV1Alpha2 CoordinationV1Alpha2 { get; }

    public CoordinationV1Beta1 CoordinationV1Beta1 { get; }

    public CoreApi CoreApi { get; }

    public CoreV1 CoreV1 { get; }

    public Discovery Discovery { get; }

    public DiscoveryV1 DiscoveryV1 { get; }

    public Events Events { get; }

    public EventsV1 EventsV1 { get; }

    public FlowcontrolApiserver FlowcontrolApiserver { get; }

    public FlowcontrolApiserverV1 FlowcontrolApiserverV1 { get; }

    public InternalApiserver InternalApiserver { get; }

    public InternalApiserverV1Alpha1 InternalApiserverV1Alpha1 { get; }

    public Lifecycle Lifecycle { get; }

    public LifecycleV1Alpha1 LifecycleV1Alpha1 { get; }

    public Logs Logs { get; }

    public Networking Networking { get; }

    public NetworkingV1 NetworkingV1 { get; }

    public Node Node { get; }

    public NodeV1 NodeV1 { get; }

    public Openid Openid { get; }

    public Policy Policy { get; }

    public PolicyV1 PolicyV1 { get; }

    public RbacAuthorization RbacAuthorization { get; }

    public RbacAuthorizationV1 RbacAuthorizationV1 { get; }

    public Resource Resource { get; }

    public ResourceV1 ResourceV1 { get; }

    public ResourceV1Alpha3 ResourceV1Alpha3 { get; }

    public ResourceV1Beta1 ResourceV1Beta1 { get; }

    public ResourceV1Beta2 ResourceV1Beta2 { get; }

    public Scheduling Scheduling { get; }

    public SchedulingV1 SchedulingV1 { get; }

    public SchedulingV1Alpha3 SchedulingV1Alpha3 { get; }

    public SchedulingV1Beta1 SchedulingV1Beta1 { get; }

    public Storage Storage { get; }

    public StorageV1 StorageV1 { get; }

    public Storagemigration Storagemigration { get; }

    public StoragemigrationV1 StoragemigrationV1 { get; }

    public StoragemigrationV1Beta1 StoragemigrationV1Beta1 { get; }

    public VersionApi VersionApi { get; }
}
