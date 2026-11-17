namespace System.Net;

[DefaultMember("Item")]
public class CookieCollection : T, T4
{
	private struct RecognizedAttribute
	{
		private string m_name; //Field offset: 0x0
		private CookieToken m_token; //Field offset: 0x8

		internal CookieToken Token
		{
			 get { } //Length: 8
		}

		internal RecognizedAttribute(string name, CookieToken token) { }

		internal CookieToken get_Token() { }

		internal bool IsEqualTo(string value) { }

	}

	internal enum Stamp : int
	{
		Check = null,
		Set = null,
		SetToUnused = null,
		SetToMaxUsed = null,
	}

	internal int m_version; //Field offset: 0x10
	private ArrayList m_list; //Field offset: 0x18
	private DateTime m_TimeStamp; //Field offset: 0x20
	private bool m_has_other_versions; //Field offset: 0x28
	[OptionalField]
	private bool m_IsReadOnly; //Field offset: 0x29

	public int Count
	{
		 get { } //Length: 32
	}

	internal bool IsOtherVersionSeen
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

	public Cookie Item
	{
		 get { } //Length: 232
	}

	public Cookie Item
	{
		 get { } //Length: 720
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public CookieCollection() { }

	internal CookieCollection(bool IsReadOnly) { }

	public void Add(Cookie cookie) { }

	public void Add(CookieCollection cookies) { }

	public void CopyTo(Cookie[] array, int index) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	internal bool get_IsOtherVersionSeen() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public Cookie get_Item(string name) { }

	public Cookie get_Item(int index) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	internal int IndexOf(Cookie cookie) { }

	internal int InternalAdd(Cookie cookie, bool isStrict) { }

	internal void RemoveAt(int idx) { }

	internal DateTime TimeStamp(Stamp how) { }

}

