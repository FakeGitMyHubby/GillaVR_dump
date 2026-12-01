namespace System.ComponentModel;

public class DoWorkEventArgs : CancelEventArgs
{
	private object result; //Field offset: 0x18
	private object argument; //Field offset: 0x20

	public object Argument
	{
		 get { } //Length: 8
	}

	public object Result
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DoWorkEventArgs(object argument) { }

	public object get_Argument() { }

	public object get_Result() { }

	public void set_Result(object value) { }

}

