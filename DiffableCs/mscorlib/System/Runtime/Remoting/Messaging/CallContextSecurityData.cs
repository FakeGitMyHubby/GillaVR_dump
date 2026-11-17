namespace System.Runtime.Remoting.Messaging;

internal class CallContextSecurityData : T
{
	private IPrincipal _principal; //Field offset: 0x10

	internal bool HasInfo
	{
		 get { } //Length: 16
	}

	public CallContextSecurityData() { }

	public object Clone() { }

	internal bool get_HasInfo() { }

}

