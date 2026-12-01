namespace UnityEngine.InputSystem.Utilities;

internal struct TypeTable
{
	private sealed class <Tokenize>d__8 : IList<PlayerRef>, T, IList<Polygon>, T, IList<PolygonPoint>
	{
		private int <>1__state; //Field offset: 0x10
		private Substring <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private string str; //Field offset: 0x30
		public string <>3__str; //Field offset: 0x38
		private int <length>5__2; //Field offset: 0x40
		private int <endPos>5__3; //Field offset: 0x44

		private Substring System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.Utilities.Substring>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public <Tokenize>d__8(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<Substring> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.Utilities.Substring>.GetEnumerator() { }

		private Substring System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.Utilities.Substring>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public Dictionary<InternedString, Type> table; //Field offset: 0x0
	private InputManager m_Manager; //Field offset: 0x8

	public IEnumerable<InternedString> internedNames
	{
		 get { } //Length: 80
	}

	public IEnumerable<string> names
	{
		 get { } //Length: 300
	}

	public void AddTypeRegistration(string name, Type type) { }

	public InternedString FindNameForType(Type type) { }

	public IEnumerable<InternedString> get_internedNames() { }

	public IEnumerable<string> get_names() { }

	public void Initialize(InputManager manager) { }

	public Type LookupTypeRegistration(string name) { }

	private Type TryLookupTypeRegistration(InternedString internedName) { }

}

