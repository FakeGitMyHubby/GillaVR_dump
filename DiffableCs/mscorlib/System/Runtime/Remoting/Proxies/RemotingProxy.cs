namespace System.Runtime.Remoting.Proxies;

internal class RemotingProxy : RealProxy, T
{
	private static MethodInfo _cache_GetTypeMethod; //Field offset: 0x0
	private static MethodInfo _cache_GetHashCodeMethod; //Field offset: 0x8
	private IMessageSink _sink; //Field offset: 0x50
	private bool _hasEnvoySink; //Field offset: 0x58
	private ConstructionCall _ctorCall; //Field offset: 0x60

	public string TypeName
	{
		 get { } //Length: 312
	}

	private static RemotingProxy() { }

	internal RemotingProxy(Type type, ClientIdentity identity) { }

	internal RemotingProxy(Type type, string activationUrl, object[] activationAttributes) { }

	internal IMessage ActivateRemoteObject(IMethodMessage request) { }

	internal void AttachIdentity(Identity identity) { }

	public bool CanCastTo(Type fromType, object o) { }

	protected override void Finalize() { }

	public string get_TypeName() { }

	public override IMessage Invoke(IMessage request) { }

}

