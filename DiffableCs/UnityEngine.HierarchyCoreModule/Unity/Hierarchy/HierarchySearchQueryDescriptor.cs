namespace Unity.Hierarchy;

[NativeAsStruct]
[NativeHeader("Modules/HierarchyCore/Public/HierarchySearch.h")]
[RequiredByNativeCode]
public sealed class HierarchySearchQueryDescriptor
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyCommandList cmdList) { }

	}

	[NoAutoStaticsCleanup]
	private static readonly HashSet<string> s_SystemFilters; //Field offset: 0x0
	[NoAutoStaticsCleanup]
	private static readonly HierarchySearchQueryDescriptor s_Empty; //Field offset: 0x8
	[NoAutoStaticsCleanup]
	private static readonly HierarchySearchQueryDescriptor s_InvalidQuery; //Field offset: 0x10
	private string m_Query; //Field offset: 0x10
	[CompilerGenerated]
	private HierarchySearchFilter[] <SystemFilters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private HierarchySearchFilter[] <Filters>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string[] <TextValues>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Strict>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <Invalid>k__BackingField; //Field offset: 0x31

	public HierarchySearchFilter[] Filters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Invalid
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Query
	{
		 get { } //Length: 172
	}

	public bool Strict
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HierarchySearchFilter[] SystemFilters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string[] TextValues
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static HierarchySearchQueryDescriptor() { }

	public HierarchySearchQueryDescriptor(HierarchySearchFilter[] filters = null, string[] textValues = null) { }

	internal string BuildFilterQuery() { }

	internal string BuildQuery() { }

	internal string BuildSystemFilterQuery() { }

	internal string BuildTextQuery() { }

	[CompilerGenerated]
	public HierarchySearchFilter[] get_Filters() { }

	public string get_Query() { }

	[CompilerGenerated]
	public HierarchySearchFilter[] get_SystemFilters() { }

	[CompilerGenerated]
	public string[] get_TextValues() { }

	[CompilerGenerated]
	private void set_Filters(HierarchySearchFilter[] value) { }

	[CompilerGenerated]
	public void set_Invalid(bool value) { }

	[CompilerGenerated]
	public void set_Strict(bool value) { }

	[CompilerGenerated]
	private void set_SystemFilters(HierarchySearchFilter[] value) { }

	[CompilerGenerated]
	private void set_TextValues(string[] value) { }

	public override string ToString() { }

	private static T[] Where(IEnumerable<T> src, Func<T, bool> pred) { }

}

