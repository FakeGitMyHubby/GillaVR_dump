namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class JPropertyKeyedCollection
{
	private static readonly IEqualityComparer<string> Comparer; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, JToken> _dictionary; //Field offset: 0x18

	public JToken Item
	{
		 get { } //Length: 192
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 88
	}

	public ICollection<JToken> Values
	{
		 get { } //Length: 88
	}

	private static JPropertyKeyedCollection() { }

	public JPropertyKeyedCollection() { }

	private void AddKey(string key, JToken item) { }

	protected void ChangeItemKey(JToken item, string newKey) { }

	protected override void ClearItems() { }

	public bool Compare(JPropertyKeyedCollection other) { }

	public bool Contains(string key) { }

	private bool ContainsItem(JToken item) { }

	private void EnsureDictionary() { }

	public JToken get_Item(string key) { }

	public ICollection<string> get_Keys() { }

	public ICollection<JToken> get_Values() { }

	private string GetKeyForItem(JToken item) { }

	public int IndexOfReference(JToken t) { }

	protected override void InsertItem(int index, JToken item) { }

	public bool Remove(string key) { }

	protected override void RemoveItem(int index) { }

	private void RemoveKey(string key) { }

	protected override void SetItem(int index, JToken item) { }

	public bool TryGetValue(string key, out JToken value) { }

}

