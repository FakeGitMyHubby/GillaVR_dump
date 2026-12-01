namespace Unity.Hierarchy;

public struct HierarchySearchFilter
{
	private static readonly char[] s_WhiteSpaces; //Field offset: 0x0
	private static readonly HierarchySearchFilter s_Invalid; //Field offset: 0x8
	private string <Name>k__BackingField; //Field offset: 0x0
	private string <Value>k__BackingField; //Field offset: 0x8
	private float <NumValue>k__BackingField; //Field offset: 0x10
	private HierarchySearchFilterOperator <Op>k__BackingField; //Field offset: 0x14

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
		 get { } //Length: 8
	}

	public HierarchySearchFilterOperator Op
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 8
	}

	private static HierarchySearchFilter() { }

	public static HierarchySearchFilter get_Invalid() { }

	public bool get_IsValid() { }

	public string get_Name() { }

	public HierarchySearchFilterOperator get_Op() { }

	public string get_Value() { }

	internal static string QuoteStringIfNeeded(string s) { }

	public static string ToString(HierarchySearchFilterOperator op) { }

	public override string ToString() { }

}

