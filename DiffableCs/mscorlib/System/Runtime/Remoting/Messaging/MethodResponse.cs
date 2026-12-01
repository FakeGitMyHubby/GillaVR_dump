namespace System.Runtime.Remoting.Messaging;

public class MethodResponse : T, IDictionary<string, KeyValuePair<Type, SetDelegate>>, T, IDictionary<string, JsonSchema>, T
{
	private string _methodName; //Field offset: 0x10
	private string _uri; //Field offset: 0x18
	private string _typeName; //Field offset: 0x20
	private MethodBase _methodBase; //Field offset: 0x28
	private object _returnValue; //Field offset: 0x30
	private Exception _exception; //Field offset: 0x38
	private Type[] _methodSignature; //Field offset: 0x40
	private ArgInfo _inArgInfo; //Field offset: 0x48
	private object[] _args; //Field offset: 0x50
	private object[] _outArgs; //Field offset: 0x58
	private IMethodCallMessage _callMsg; //Field offset: 0x60
	private LogicalCallContext _callContext; //Field offset: 0x68
	private Identity _targetIdentity; //Field offset: 0x70
	protected IDictionary ExternalProperties; //Field offset: 0x78
	protected IDictionary InternalProperties; //Field offset: 0x80

	public int ArgCount
	{
		 get { } //Length: 24
	}

	public object[] Args
	{
		 get { } //Length: 8
	}

	public Exception Exception
	{
		 get { } //Length: 8
	}

	public LogicalCallContext LogicalCallContext
	{
		 get { } //Length: 112
	}

	public MethodBase MethodBase
	{
		 get { } //Length: 284
	}

	public string MethodName
	{
		 get { } //Length: 204
	}

	public object MethodSignature
	{
		 get { } //Length: 296
	}

	public object[] OutArgs
	{
		 get { } //Length: 208
	}

	public virtual IDictionary Properties
	{
		 get { } //Length: 148
	}

	public object ReturnValue
	{
		 get { } //Length: 8
	}

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public string TypeName
	{
		 get { } //Length: 204
	}

	public string Uri
	{
		 get { } //Length: 204
		 set { } //Length: 8
	}

	internal MethodResponse(Exception e, IMethodCallMessage msg) { }

	internal MethodResponse(object returnValue, object[] outArgs, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	internal MethodResponse(IMethodCallMessage msg, CADMethodReturnMessage retmsg) { }

	internal MethodResponse(SerializationInfo info, StreamingContext context) { }

	public int get_ArgCount() { }

	public object[] get_Args() { }

	public Exception get_Exception() { }

	public LogicalCallContext get_LogicalCallContext() { }

	public MethodBase get_MethodBase() { }

	public string get_MethodName() { }

	public object get_MethodSignature() { }

	public object[] get_OutArgs() { }

	public virtual IDictionary get_Properties() { }

	public object get_ReturnValue() { }

	public string get_TypeName() { }

	public string get_Uri() { }

	public object GetArg(int argNum) { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal void InitMethodProperty(string key, object value) { }

	public void set_Uri(string value) { }

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}

