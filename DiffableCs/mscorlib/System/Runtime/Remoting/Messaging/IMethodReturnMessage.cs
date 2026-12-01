namespace System.Runtime.Remoting.Messaging;

public interface IMethodReturnMessage : T, IDictionary<TElement, TDictionary>
{

	public Exception Exception
	{
		 get { } //Length: 0
	}

	public object[] OutArgs
	{
		 get { } //Length: 0
	}

	public object ReturnValue
	{
		 get { } //Length: 0
	}

	public Exception get_Exception() { }

	public object[] get_OutArgs() { }

	public object get_ReturnValue() { }

}

