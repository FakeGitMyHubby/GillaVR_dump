namespace System.Text.RegularExpressions;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(System.Text.RegularExpressions.CollectionDebuggerProxy`1<System.Text.RegularExpressions.Group>))]
[DefaultMember("Item")]
public class GroupCollection : T, TValue, T, TValue, T, TResult, T, TValue
{
	private class BuiltInUriParser : UriParser
	{

		internal BuiltInUriParser(string lwrCaseScheme, int defaultPort, UriSyntaxFlags syntaxFlags) { }

	}

	private readonly Match _match; //Field offset: 0x10
	private readonly Hashtable _captureMap; //Field offset: 0x18
	private Group[] _groups; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 36
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public Group Item
	{
		 get { } //Length: 4
	}

	public Group Item
	{
		 get { } //Length: 144
	}

	public object SyncRoot
	{
		 get { } //Length: 8
	}

	private Group System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.Item
	{
		 get { } //Length: 4
		 set { } //Length: 76
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 8
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 4
		 set { } //Length: 76
	}

	internal GroupCollection(Match match, Hashtable caps) { }

	internal GroupCollection() { }

	public void CopyTo(Array array, int arrayIndex) { }

	public void CopyTo(Group[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public Group get_Item(int groupnum) { }

	public Group get_Item(string groupname) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	private Group GetGroup(int groupnum) { }

	private Group GetGroupImpl(int groupnum) { }

	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Add(Group item) { }

	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Contains(Group item) { }

	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Remove(Group item) { }

	private IEnumerator<Group> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Group>.GetEnumerator() { }

	private Group System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.get_Item(int index) { }

	private int System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.IndexOf(Group item) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.Insert(int index, Group item) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.set_Item(int index, Group value) { }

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

