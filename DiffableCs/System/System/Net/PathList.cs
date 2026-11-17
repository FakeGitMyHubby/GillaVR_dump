namespace System.Net;

[DefaultMember("Item")]
internal class PathList
{
	private class CookieCollectionEnumerator : T4
	{
		private CookieCollection m_cookies; //Field offset: 0x10
		private int m_count; //Field offset: 0x18
		private int m_index; //Field offset: 0x1C
		private int m_version; //Field offset: 0x20

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		internal CookieCollectionEnumerator(CookieCollection cookies) { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private SortedList m_list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 32
	}

	public object Item
	{
		 get { } //Length: 32
		 set { } //Length: 304
	}

	public object SyncRoot
	{
		 get { } //Length: 32
	}

	public ICollection Values
	{
		 get { } //Length: 32
	}

	public PathList() { }

	public int get_Count() { }

	public object get_Item(string s) { }

	public object get_SyncRoot() { }

	public ICollection get_Values() { }

	public int GetCookiesCount() { }

	public IEnumerator GetEnumerator() { }

	public void set_Item(string s, object value) { }

}

