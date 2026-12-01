namespace System.Runtime.Remoting.Messaging;

internal class ErrorMessage : T, IDictionary<TElement, TDictionary>, T
{
	private string _uri; //Field offset: 0x10

	public int ArgCount
	{
		 get { } //Length: 8
	}

	public object[] Args
	{
		 get { } //Length: 8
	}

	public LogicalCallContext LogicalCallContext
	{
		 get { } //Length: 8
	}

	public MethodBase MethodBase
	{
		 get { } //Length: 8
	}

	public string MethodName
	{
		 get { } //Length: 64
	}

	public object MethodSignature
	{
		 get { } //Length: 8
	}

	public virtual IDictionary Properties
	{
		 get { } //Length: 8
	}

	public string TypeName
	{
		 get { } //Length: 64
	}

	public string Uri
	{
		 get { } //Length: 8
	}

	public ErrorMessage() { }

	public int get_ArgCount() { }

	public object[] get_Args() { }

	public LogicalCallContext get_LogicalCallContext() { }

	public MethodBase get_MethodBase() { }

	public string get_MethodName() { }

	public object get_MethodSignature() { }

	public virtual IDictionary get_Properties() { }

	public string get_TypeName() { }

	public string get_Uri() { }

	public object GetArg(int arg_num) { }

}

