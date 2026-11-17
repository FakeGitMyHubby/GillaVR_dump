namespace System.ComponentModel;

[AttributeUsage(4, AllowMultiple = True, Inherited = True)]
public sealed class ToolboxItemFilterAttribute : Attribute
{
	private string _typeId; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FilterString>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ToolboxItemFilterType <FilterType>k__BackingField; //Field offset: 0x20

	public string FilterString
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ToolboxItemFilterType FilterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 100
	}

	public ToolboxItemFilterAttribute(string filterString) { }

	public ToolboxItemFilterAttribute(string filterString, ToolboxItemFilterType filterType) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_FilterString() { }

	[CompilerGenerated]
	public ToolboxItemFilterType get_FilterType() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

	public override bool Match(object obj) { }

	public override string ToString() { }

}

