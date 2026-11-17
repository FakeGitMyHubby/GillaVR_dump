namespace System.Runtime.Remoting.Contexts;

internal class DynamicPropertyCollection
{
	private delegate RenewalDelegate
	{

		public RenewalDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ILease lease, AsyncCallback callback, object object) { }

		public virtual TimeSpan EndInvoke(IAsyncResult result) { }

		public virtual TimeSpan Invoke(ILease lease) { }

	}

	private ArrayList _properties; //Field offset: 0x10

	public bool HasProperties
	{
		 get { } //Length: 48
	}

	public DynamicPropertyCollection() { }

	private int FindProperty(string name) { }

	public bool get_HasProperties() { }

	public void NotifyMessage(bool start, IMessage msg, bool client_site, bool async) { }

	public bool RegisterDynamicProperty(IDynamicProperty prop) { }

	public bool UnregisterDynamicProperty(string name) { }

}

