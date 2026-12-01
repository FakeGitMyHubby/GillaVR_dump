namespace System.Runtime.Remoting.Messaging;

public class MethodCall : T, IDictionary<TValue, TDictionary>, T, IDictionary<MemberInfo, GetDelegate>, T
{
	private string _uri; //Field offset: 0x10
	private string _typeName; //Field offset: 0x18
	private string _methodName; //Field offset: 0x20
	private object[] _args; //Field offset: 0x28
	private Type[] _methodSignature; //Field offset: 0x30
	private MethodBase _methodBase; //Field offset: 0x38
	private LogicalCallContext _callContext; //Field offset: 0x40
	private Identity _targetIdentity; //Field offset: 0x48
	private Type[] _genericArguments; //Field offset: 0x50
	protected IDictionary ExternalProperties; //Field offset: 0x58
	protected IDictionary InternalProperties; //Field offset: 0x60

	public int ArgCount
	{
		 get { } //Length: 24
	}

	public object[] Args
	{
		 get { } //Length: 8
	}

	private Type[] GenericArguments
	{
		 get { } //Length: 84
	}

	public LogicalCallContext LogicalCallContext
	{
		 get { } //Length: 112
	}

	public MethodBase MethodBase
	{
		 get { } //Length: 48
	}

	public string MethodName
	{
		 get { } //Length: 72
	}

	public object MethodSignature
	{
		 get { } //Length: 328
	}

	public virtual IDictionary Properties
	{
		 get { } //Length: 48
	}

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string TypeName
	{
		 get { } //Length: 92
	}

	public string Uri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal MethodCall(SerializationInfo info, StreamingContext context) { }

	internal MethodCall(CADMethodCallMessage msg) { }

	internal MethodCall() { }

	private Type CastTo(string clientType, Type serverType) { }

	internal void CopyFrom(IMethodMessage call) { }

	public int get_ArgCount() { }

	public object[] get_Args() { }

	private Type[] get_GenericArguments() { }

	public LogicalCallContext get_LogicalCallContext() { }

	public MethodBase get_MethodBase() { }

	public string get_MethodName() { }

	public object get_MethodSignature() { }

	public virtual IDictionary get_Properties() { }

	public string get_TypeName() { }

	public string get_Uri() { }

	public object GetArg(int argNum) { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private static string GetTypeNameFromAssemblyQualifiedName(string aqname) { }

	public virtual void Init() { }

	internal virtual void InitDictionary() { }

	internal virtual void InitMethodProperty(string key, object value) { }

	public void ResolveMethod() { }

	public void set_Uri(string value) { }

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}

