namespace UnityEngine.UIElements.Layout;

internal struct LayoutConfigData
{
	public float PointScaleFactor; //Field offset: 0x0
	public int ManagedMeasureFunctionIndex; //Field offset: 0x4
	public int ManagedBaselineFunctionIndex; //Field offset: 0x8
	public bool ShouldLog; //Field offset: 0xC

	public static LayoutConfigData Default
	{
		 get { } //Length: 12
	}

	public static LayoutConfigData get_Default() { }

}

