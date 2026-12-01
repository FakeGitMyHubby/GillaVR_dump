namespace UnityEngine.Categorization;

public abstract class InfoAttribute : Attribute
{
	private int <Order>k__BackingField; //Field offset: 0x10
	private string <Name>k__BackingField; //Field offset: 0x18
	private string <Description>k__BackingField; //Field offset: 0x20

	public string Name
	{
		 set { } //Length: 8
	}

	public int Order
	{
		 set { } //Length: 8
	}

	protected InfoAttribute() { }

	public void set_Name(string value) { }

	public void set_Order(int value) { }

}

