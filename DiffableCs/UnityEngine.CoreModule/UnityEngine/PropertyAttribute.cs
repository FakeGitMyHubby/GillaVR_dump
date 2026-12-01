namespace UnityEngine;

public abstract class PropertyAttribute : Attribute
{
	private int <order>k__BackingField; //Field offset: 0x10
	private readonly bool <applyToCollection>k__BackingField; //Field offset: 0x14

	public int order
	{
		 set { } //Length: 8
	}

	protected PropertyAttribute() { }

	protected PropertyAttribute(bool applyToCollection) { }

	public void set_order(int value) { }

}

