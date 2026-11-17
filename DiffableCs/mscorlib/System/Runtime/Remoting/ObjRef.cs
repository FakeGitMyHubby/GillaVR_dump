namespace System.Runtime.Remoting;

[ComVisible(True)]
public class ObjRef : T, T1
{
	private static int MarshalledObjectRef; //Field offset: 0x0
	private static int WellKnowObjectRef; //Field offset: 0x4
	private IChannelInfo channel_info; //Field offset: 0x10
	private string uri; //Field offset: 0x18
	private IRemotingTypeInfo typeInfo; //Field offset: 0x20
	private IEnvoyInfo envoyInfo; //Field offset: 0x28
	private int flags; //Field offset: 0x30
	private Type _serverType; //Field offset: 0x38

	public virtual IChannelInfo ChannelInfo
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 8
	}

	public virtual IEnvoyInfo EnvoyInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool IsReferenceToWellKnow
	{
		 get { } //Length: 104
	}

	internal Type ServerType
	{
		 get { } //Length: 300
	}

	public virtual IRemotingTypeInfo TypeInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual string URI
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static ObjRef() { }

	protected ObjRef(SerializationInfo info, StreamingContext context) { }

	internal ObjRef(Type type, string url, object remoteChannelData) { }

	public ObjRef() { }

	internal ObjRef(string uri, IChannelInfo cinfo) { }

	internal ObjRef DeserializeInTheCurrentDomain(int domainId, byte[] tInfo) { }

	[ReliabilityContract(3, 2)]
	public virtual IChannelInfo get_ChannelInfo() { }

	public virtual IEnvoyInfo get_EnvoyInfo() { }

	internal bool get_IsReferenceToWellKnow() { }

	internal Type get_ServerType() { }

	public virtual IRemotingTypeInfo get_TypeInfo() { }

	public virtual string get_URI() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public virtual object GetRealObject(StreamingContext context) { }

	internal byte[] SerializeType() { }

	public virtual void set_EnvoyInfo(IEnvoyInfo value) { }

	public virtual void set_TypeInfo(IRemotingTypeInfo value) { }

	public virtual void set_URI(string value) { }

	internal void UpdateChannelInfo() { }

}

