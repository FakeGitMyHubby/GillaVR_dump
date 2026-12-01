namespace System.Runtime.Remoting.Messaging;

internal class MonoMethodMessage : IDictionary<string, JsonSchema>, T, IDictionary<string, JsonSchema>, T, IDictionary<string, JsonSchemaModel>
{
	private RuntimeMethodInfo method; //Field offset: 0x10
	private object[] args; //Field offset: 0x18
	private string[] names; //Field offset: 0x20
	private byte[] arg_types; //Field offset: 0x28
	public LogicalCallContext ctx; //Field offset: 0x30
	public object rval; //Field offset: 0x38
	public Exception exc; //Field offset: 0x40
	private AsyncResult asyncResult; //Field offset: 0x48
	private CallType call_type; //Field offset: 0x50
	private string uri; //Field offset: 0x58
	private MCMDictionary properties; //Field offset: 0x60
	private Identity identity; //Field offset: 0x68
	private Type[] methodSignature; //Field offset: 0x70

	public int ArgCount
	{
		 get { } //Length: 56
	}

	public object[] Args
	{
		 get { } //Length: 8
	}

	public AsyncResult AsyncResult
	{
		 get { } //Length: 8
	}

	internal CallType CallType
	{
		 get { } //Length: 124
	}

	public Exception Exception
	{
		 get { } //Length: 8
	}

	public LogicalCallContext LogicalCallContext
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MethodBase MethodBase
	{
		 get { } //Length: 8
	}

	public string MethodName
	{
		 get { } //Length: 84
	}

	public object MethodSignature
	{
		 get { } //Length: 308
	}

	public int OutArgCount
	{
		 get { } //Length: 100
	}

	public object[] OutArgs
	{
		 get { } //Length: 320
	}

	public IDictionary Properties
	{
		 get { } //Length: 116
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

	public string TypeName
	{
		 get { } //Length: 104
	}

	public string Uri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MonoMethodMessage(MethodBase method, object[] out_args) { }

	internal MonoMethodMessage(MethodInfo minfo, object[] in_args, object[] out_args) { }

	public MonoMethodMessage(Type type, string methodName, object[] in_args) { }

	public int get_ArgCount() { }

	public object[] get_Args() { }

	public AsyncResult get_AsyncResult() { }

	internal CallType get_CallType() { }

	public Exception get_Exception() { }

	public LogicalCallContext get_LogicalCallContext() { }

	public MethodBase get_MethodBase() { }

	public string get_MethodName() { }

	public object get_MethodSignature() { }

	public int get_OutArgCount() { }

	public object[] get_OutArgs() { }

	public IDictionary get_Properties() { }

	public object get_ReturnValue() { }

	public string get_TypeName() { }

	public string get_Uri() { }

	public object GetArg(int arg_num) { }

	private static MethodInfo GetMethodInfo(Type type, string methodName) { }

	internal void InitMessage(RuntimeMethodInfo method, object[] out_args) { }

	public bool NeedsOutProcessing(out int outCount) { }

	public void set_LogicalCallContext(LogicalCallContext value) { }

	public void set_Uri(string value) { }

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

}

