namespace System.Runtime.Remoting.Messaging;

public class ReturnMessage : IDictionary<string, JsonSchemaNode>, T, IDictionary<string, JsonSchemaType>, T
{
	private object[] _outArgs; //Field offset: 0x10
	private object[] _args; //Field offset: 0x18
	private LogicalCallContext _callCtx; //Field offset: 0x20
	private object _returnValue; //Field offset: 0x28
	private string _uri; //Field offset: 0x30
	private Exception _exception; //Field offset: 0x38
	private MethodBase _methodBase; //Field offset: 0x40
	private string _methodName; //Field offset: 0x48
	private Type[] _methodSignature; //Field offset: 0x50
	private string _typeName; //Field offset: 0x58
	private MethodReturnDictionary _properties; //Field offset: 0x60
	private Identity _targetIdentity; //Field offset: 0x68
	private ArgInfo _inArgInfo; //Field offset: 0x70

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
		 get { } //Length: 8
	}

	public string MethodName
	{
		 get { } //Length: 100
	}

	public object MethodSignature
	{
		 get { } //Length: 328
	}

	public object[] OutArgs
	{
		 get { } //Length: 196
	}

	public virtual IDictionary Properties
	{
		 get { } //Length: 116
	}

	public virtual object ReturnValue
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
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string TypeName
	{
		 get { } //Length: 120
	}

	public string Uri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReturnMessage(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm) { }

	public ReturnMessage(Exception e, IMethodCallMessage mcm) { }

	public int get_ArgCount() { }

	public object[] get_Args() { }

	public Exception get_Exception() { }

	public LogicalCallContext get_LogicalCallContext() { }

	public MethodBase get_MethodBase() { }

	public string get_MethodName() { }

	public object get_MethodSignature() { }

	public object[] get_OutArgs() { }

	public virtual IDictionary get_Properties() { }

	public virtual object get_ReturnValue() { }

	public string get_TypeName() { }

	public string get_Uri() { }

	public object GetArg(int argNum) { }

	public void set_Uri(string value) { }

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}

