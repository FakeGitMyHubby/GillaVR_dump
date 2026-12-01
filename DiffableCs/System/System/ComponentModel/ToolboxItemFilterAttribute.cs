namespace System.ComponentModel;

public sealed class ToolboxItemFilterAttribute : Attribute
{
	private string _typeId; //Field offset: 0x10
	private readonly string <FilterString>k__BackingField; //Field offset: 0x18
	private readonly ToolboxItemFilterType <FilterType>k__BackingField; //Field offset: 0x20

	public string FilterString
	{
		 get { } //Length: 8
	}

	public ToolboxItemFilterType FilterType
	{
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 100
	}

	public ToolboxItemFilterAttribute(string filterString) { }

	public ToolboxItemFilterAttribute(string filterString, ToolboxItemFilterType filterType) { }

	public override bool Equals(object obj) { }

	public string get_FilterString() { }

	public ToolboxItemFilterType get_FilterType() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

	public override bool Match(object obj) { }

	public override string ToString() { }

}

