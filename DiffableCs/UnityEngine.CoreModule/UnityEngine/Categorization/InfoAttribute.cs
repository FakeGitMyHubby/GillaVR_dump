namespace UnityEngine.Categorization;

[AttributeUsage(4, Inherited = True, AllowMultiple = False)]
public abstract class InfoAttribute : Attribute
{
	[CompilerGenerated]
	private int <Order>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x20

	public string Name
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int Order
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected InfoAttribute() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Order(int value) { }

}

