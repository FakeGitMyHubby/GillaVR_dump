namespace System.ComponentModel;

public class DescriptionAttribute : Attribute
{
	public static readonly DescriptionAttribute Default; //Field offset: 0x0
	private string <DescriptionValue>k__BackingField; //Field offset: 0x10

	public virtual string Description
	{
		 get { } //Length: 8
	}

	protected string DescriptionValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static DescriptionAttribute() { }

	public DescriptionAttribute() { }

	public DescriptionAttribute(string description) { }

	public override bool Equals(object obj) { }

	public virtual string get_Description() { }

	protected string get_DescriptionValue() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	protected void set_DescriptionValue(string value) { }

}

