namespace PlayFab.Json;

[DefaultMember("Item")]
[EditorBrowsable(1)]
[GeneratedCode("simple-json", "1.0.0")]
public class JsonObject : Action<GetItemsResponse>, T, Action<GetKongregateResponse>, T
{
	private const int DICTIONARY_DEFAULT_SIZE = null; //Field offset: 0x0
	private readonly Dictionary<string, object> _members; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 80
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 88
		 set { } //Length: 104
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 80
	}

	public ICollection<object> Values
	{
		 get { } //Length: 80
	}

	public JsonObject() { }

	public JsonObject(IEqualityComparer<string> comparer) { }

	public void Add(string key, object value) { }

	public void Add(KeyValuePair<string, object> item) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, object> item) { }

	public bool ContainsKey(string key) { }

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public object get_Item(string key) { }

	public object get_Item(int index) { }

	public ICollection<string> get_Keys() { }

	public ICollection<object> get_Values() { }

	internal static object GetAtIndex(IDictionary<string, object> obj, int index) { }

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator() { }

	public bool Remove(string key) { }

	public bool Remove(KeyValuePair<string, object> item) { }

	public void set_Item(string key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

	public bool TryGetValue(string key, out object value) { }

}

