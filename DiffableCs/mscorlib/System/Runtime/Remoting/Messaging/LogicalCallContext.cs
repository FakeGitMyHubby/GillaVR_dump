namespace System.Runtime.Remoting.Messaging;

public sealed class LogicalCallContext : T, IDictionary<TKey, TValue>
{
	private struct ProcessMessageRes
	{
		public byte[] arrResponse; //Field offset: 0x0
		public CADMethodReturnMessage cadMrm; //Field offset: 0x8

	}

	private static Type s_callContextType; //Field offset: 0x0
	private Hashtable m_Datastore; //Field offset: 0x10
	private CallContextRemotingData m_RemotingData; //Field offset: 0x18
	private CallContextSecurityData m_SecurityData; //Field offset: 0x20
	private object m_HostContext; //Field offset: 0x28
	private bool m_IsCorrelationMgr; //Field offset: 0x30

	private Hashtable Datastore
	{
		 get { } //Length: 112
	}

	public bool HasInfo
	{
		 get { } //Length: 96
	}

	private bool HasUserData
	{
		 get { } //Length: 44
	}

	private static LogicalCallContext() { }

	internal LogicalCallContext() { }

	internal LogicalCallContext(SerializationInfo info, StreamingContext context) { }

	public object Clone() { }

	private Hashtable get_Datastore() { }

	public bool get_HasInfo() { }

	private bool get_HasUserData() { }

	public object GetData(string name) { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal void Merge(LogicalCallContext lc) { }

	public void SetData(string name, object data) { }

}

