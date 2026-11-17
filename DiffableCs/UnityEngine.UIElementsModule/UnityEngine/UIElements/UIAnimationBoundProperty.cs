namespace UnityEngine.UIElements;

internal struct UIAnimationBoundProperty
{
	public int elementIndex; //Field offset: 0x0
	public int propertyId; //Field offset: 0x4
	public int channel; //Field offset: 0x8
	public float currentValue; //Field offset: 0xC
	public EntityId currentObjectValue; //Field offset: 0x10
	private uint hash; //Field offset: 0x18
	private int currentValueUpToDate; //Field offset: 0x1C

}

