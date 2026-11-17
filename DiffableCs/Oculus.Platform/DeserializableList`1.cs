//Type is in global namespace

[DefaultMember("Item")]
[JsonConverter(typeof(DeserializableListConverter))]
[Preserve]
public class DeserializableList`1 : T, IEnumerable<KeyValuePair<K, V>>, T, IEnumerable<KeyValuePair<K, V>>
{
	[CompilerGenerated]
	private List<T> <Data>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private PagingJSON <Paging>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SummaryJSON <Summary>k__BackingField; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 192
	}

	[JsonProperty("data")]
	[Preserve]
	public List<T> Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool HasNextPage
	{
		 get { } //Length: 48
	}

	public bool HasPreviousPage
	{
		 get { } //Length: 48
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 216
		 set { } //Length: 224
	}

	public string NextUrl
	{
		 get { } //Length: 24
	}

	[JsonProperty("paging")]
	[Preserve]
	public PagingJSON Paging
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string PreviousUrl
	{
		 get { } //Length: 24
	}

	[JsonProperty("summary")]
	[Preserve]
	public SummaryJSON Summary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ulong TotalCount
	{
		 get { } //Length: 24
	}

	[Preserve]
	public DeserializableList`1() { }

	public void Add(T item) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	[CompilerGenerated]
	public List<T> get_Data() { }

	public bool get_HasNextPage() { }

	public bool get_HasPreviousPage() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public string get_NextUrl() { }

	[CompilerGenerated]
	public PagingJSON get_Paging() { }

	public string get_PreviousUrl() { }

	[CompilerGenerated]
	public SummaryJSON get_Summary() { }

	public ulong get_TotalCount() { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	[CompilerGenerated]
	public void set_Data(List<T> value) { }

	public void set_Item(int index, T value) { }

	[CompilerGenerated]
	public void set_Paging(PagingJSON value) { }

	[CompilerGenerated]
	public void set_Summary(SummaryJSON value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

