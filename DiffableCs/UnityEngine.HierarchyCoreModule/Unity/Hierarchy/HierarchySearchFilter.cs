namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchySearch.h")]
[RequiredByNativeCode]
public struct HierarchySearchFilter
{
	private static readonly char[] s_WhiteSpaces; //Field offset: 0x0
	[NoAutoStaticsCleanup]
	private static readonly HierarchySearchFilter s_Invalid; //Field offset: 0x8
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Value>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private float <NumValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HierarchySearchFilterOperator <Op>k__BackingField; //Field offset: 0x14

	[IsReadOnly]
	public static HierarchySearchFilter Invalid
	{
		 get { } //Length: 88
	}

	public bool IsValid
	{
		 get { } //Length: 100
	}

	public string Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public HierarchySearchFilterOperator Op
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public string Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	private static HierarchySearchFilter() { }

	public static HierarchySearchFilter get_Invalid() { }

	public bool get_IsValid() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public HierarchySearchFilterOperator get_Op() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Value() { }

	internal static string QuoteStringIfNeeded(string s) { }

	public static string ToString(HierarchySearchFilterOperator op) { }

	public override string ToString() { }

}

