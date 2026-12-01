namespace System.Runtime.Remoting.Messaging;

internal class MessageDictionary : IDictionary<PlayerRef, byte>, T, IDictionary<PlayerRef, int>
{
	internal struct Reader
	{
		private LogicalCallContext m_ctx; //Field offset: 0x0

		public bool HasInfo
		{
			 get { } //Length: 16
		}

		public bool IsNull
		{
			 get { } //Length: 16
		}

		public Reader(LogicalCallContext ctx) { }

		public LogicalCallContext Clone() { }

		public bool get_HasInfo() { }

		public bool get_IsNull() { }

		public object GetData(string name) { }

	}

	private IDictionary _internalProperties; //Field offset: 0x10
	protected IMethodMessage _message; //Field offset: 0x18
	private string[] _methodKeys; //Field offset: 0x20
	private bool _ownProperties; //Field offset: 0x28

	public int Count
	{
		 get { } //Length: 200
	}

	internal IDictionary InternalDictionary
	{
		 get { } //Length: 128
	}

	public bool IsFixedSize
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 308
		 set { } //Length: 4
	}

	public ICollection Keys
	{
		 get { } //Length: 1072
	}

	public string[] MethodKeys
	{
		 set { } //Length: 8
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public ICollection Values
	{
		 get { } //Length: 1036
	}

	public MessageDictionary(IMethodMessage message) { }

	public void Add(object key, object value) { }

	protected virtual IDictionary AllocInternalProperties() { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	internal IDictionary get_InternalDictionary() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	public object get_SyncRoot() { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	public IDictionary GetInternalProperties() { }

	protected virtual object GetMethodProperty(string key) { }

	internal bool HasUserData() { }

	private bool IsOverridenKey(string key) { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	public void set_MethodKeys(string[] value) { }

	protected virtual void SetMethodProperty(string key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

