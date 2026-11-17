namespace System.ComponentModel;

[AttributeUsage(708)]
public class DisplayNameAttribute : Attribute
{
	public static readonly DisplayNameAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	private string <DisplayNameValue>k__BackingField; //Field offset: 0x10

	public virtual string DisplayName
	{
		 get { } //Length: 8
	}

	protected string DisplayNameValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static DisplayNameAttribute() { }

	public DisplayNameAttribute() { }

	public DisplayNameAttribute(string displayName) { }

	public override bool Equals(object obj) { }

	public virtual string get_DisplayName() { }

	[CompilerGenerated]
	protected string get_DisplayNameValue() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	[CompilerGenerated]
	protected void set_DisplayNameValue(string value) { }

}

