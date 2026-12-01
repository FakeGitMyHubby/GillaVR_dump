namespace Unity.Hierarchy;

public sealed class HierarchySearchQueryDescriptor
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyCommandList cmdList) { }

	}

	private static readonly HashSet<string> s_SystemFilters; //Field offset: 0x0
	private static readonly HierarchySearchQueryDescriptor s_Empty; //Field offset: 0x8
	private static readonly HierarchySearchQueryDescriptor s_InvalidQuery; //Field offset: 0x10
	private string m_Query; //Field offset: 0x10
	private HierarchySearchFilter[] <SystemFilters>k__BackingField; //Field offset: 0x18
	private HierarchySearchFilter[] <Filters>k__BackingField; //Field offset: 0x20
	private string[] <TextValues>k__BackingField; //Field offset: 0x28
	private bool <Strict>k__BackingField; //Field offset: 0x30
	private bool <Invalid>k__BackingField; //Field offset: 0x31

	public HierarchySearchFilter[] Filters
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Invalid
	{
		 set { } //Length: 8
	}

	public string Query
	{
		 get { } //Length: 172
	}

	public bool Strict
	{
		 set { } //Length: 8
	}

	public HierarchySearchFilter[] SystemFilters
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string[] TextValues
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static HierarchySearchQueryDescriptor() { }

	public HierarchySearchQueryDescriptor(HierarchySearchFilter[] filters = null, string[] textValues = null) { }

	internal string BuildFilterQuery() { }

	internal string BuildQuery() { }

	internal string BuildSystemFilterQuery() { }

	internal string BuildTextQuery() { }

	public HierarchySearchFilter[] get_Filters() { }

	public string get_Query() { }

	public HierarchySearchFilter[] get_SystemFilters() { }

	public string[] get_TextValues() { }

	private void set_Filters(HierarchySearchFilter[] value) { }

	public void set_Invalid(bool value) { }

	public void set_Strict(bool value) { }

	private void set_SystemFilters(HierarchySearchFilter[] value) { }

	private void set_TextValues(string[] value) { }

	public override string ToString() { }

	private static T[] Where(IEnumerable<T> src, Func<T, bool> pred) { }

}

