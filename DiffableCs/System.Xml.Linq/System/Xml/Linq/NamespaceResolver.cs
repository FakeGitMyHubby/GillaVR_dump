namespace System.Xml.Linq;

internal struct NamespaceResolver
{
	private sealed class XHashtableState
	{
		private sealed class <GetAttributes>d__116 : PlayFabRequestEvent<LoginWithFacebookRequest>, T, PlayFabRequestEvent<LoginWithFacebookRequest>, T, PlayFabRequestEvent<LoginWithGameCenterRequest>
		{
			private int <>1__state; //Field offset: 0x10
			private XAttribute <>2__current; //Field offset: 0x18
			private int <>l__initialThreadId; //Field offset: 0x20
			public XElement <>4__this; //Field offset: 0x28
			private XName name; //Field offset: 0x30
			public XName <>3__name; //Field offset: 0x38
			private XAttribute <a>5__2; //Field offset: 0x40

			private XAttribute System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute>.Current
			{
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 8
			}

			public <GetAttributes>d__116(int <>1__state) { }

			private bool MoveNext() { }

			private IEnumerator<XAttribute> System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute>.GetEnumerator() { }

			private XAttribute System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute>.get_Current() { }

			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

			private void System.IDisposable.Dispose() { }

		}

		private int[] _buckets; //Field offset: 0x0
		private Entry<TValue>[] _entries; //Field offset: 0x0
		private int _numEntries; //Field offset: 0x0
		private ExtractKeyDelegate<TValue> _extractKey; //Field offset: 0x0

		public XHashtableState(ExtractKeyDelegate<TValue> extractKey, int capacity) { }

		private static int ComputeHashCode(string key, int index, int count) { }

		private bool FindEntry(int hashCode, string key, int index, int count, ref int entryIndex) { }

		public XHashtableState<TValue> Resize() { }

		public bool TryAdd(TValue value, out TValue newValue) { }

		public bool TryGetValue(string key, int index, int count, out TValue value) { }

	}

	private int _scope; //Field offset: 0x0
	private NamespaceDeclaration _declaration; //Field offset: 0x8
	private NamespaceDeclaration _rover; //Field offset: 0x10

	public void Add(string prefix, XNamespace ns) { }

	public void AddFirst(string prefix, XNamespace ns) { }

	public string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace) { }

	public void PopScope() { }

	public void PushScope() { }

}

