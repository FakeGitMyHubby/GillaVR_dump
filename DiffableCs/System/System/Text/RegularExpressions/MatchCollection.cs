namespace System.Text.RegularExpressions;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(System.Text.RegularExpressions.CollectionDebuggerProxy`1<System.Text.RegularExpressions.Match>))]
[DefaultMember("Item")]
public class MatchCollection : U, T, U, T, TValue, T, TValue, T
{
	private sealed class Enumerator : TValue, T, TValue
	{
		private readonly GroupCollection _collection; //Field offset: 0x10
		private int _index; //Field offset: 0x18

		public Group Current
		{
			 get { } //Length: 140
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 4
		}

		internal Enumerator(GroupCollection collection) { }

		public Group get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private readonly Regex _regex; //Field offset: 0x10
	private readonly List<Match> _matches; //Field offset: 0x18
	private bool _done; //Field offset: 0x20
	private readonly string _input; //Field offset: 0x28
	private readonly int _beginning; //Field offset: 0x30
	private readonly int _length; //Field offset: 0x34
	private int _startat; //Field offset: 0x38
	private int _prevlen; //Field offset: 0x3C

	public int Count
	{
		 get { } //Length: 92
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public virtual Match Item
	{
		 get { } //Length: 96
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	private Match System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.Item
	{
		 get { } //Length: 16
		 set { } //Length: 76
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 8
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 16
		 set { } //Length: 76
	}

	internal MatchCollection(Regex regex, string input, int beginning, int length, int startat) { }

	internal MatchCollection() { }

	public void CopyTo(Array array, int arrayIndex) { }

	public void CopyTo(Match[] array, int arrayIndex) { }

	private void EnsureInitialized() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public virtual Match get_Item(int i) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	private Match GetMatch(int i) { }

	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Add(Match item) { }

	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Contains(Match item) { }

	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Remove(Match item) { }

	private IEnumerator<Match> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Match>.GetEnumerator() { }

	private Match System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.get_Item(int index) { }

	private int System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.IndexOf(Match item) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.Insert(int index, Match item) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.set_Item(int index, Match value) { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

