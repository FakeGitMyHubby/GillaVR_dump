namespace System.ComponentModel;

public class DisplayNameAttribute : Attribute
{
	public static readonly DisplayNameAttribute Default; //Field offset: 0x0
	private string <DisplayNameValue>k__BackingField; //Field offset: 0x10

	public virtual string DisplayName
	{
		 get { } //Length: 8
	}

	protected string DisplayNameValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static DisplayNameAttribute() { }

	public DisplayNameAttribute() { }

	public DisplayNameAttribute(string displayName) { }

	public override bool Equals(object obj) { }

	public virtual string get_DisplayName() { }

	protected string get_DisplayNameValue() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	protected void set_DisplayNameValue(string value) { }

}

