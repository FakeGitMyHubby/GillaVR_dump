namespace System.Runtime.Remoting.Messaging;

internal class CallContextRemotingData : IDictionary<K, V>
{
	private string _logicalCallID; //Field offset: 0x10

	internal bool HasInfo
	{
		 get { } //Length: 16
	}

	internal string LogicalCallID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public CallContextRemotingData() { }

	public object Clone() { }

	internal bool get_HasInfo() { }

	internal string get_LogicalCallID() { }

	internal void set_LogicalCallID(string value) { }

}

