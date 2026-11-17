namespace UnityEngine.UIElements;

internal struct WorldSpaceData
{
	public static readonly Bounds k_Empty3DBounds; //Field offset: 0x0
	public Bounds localBounds3D; //Field offset: 0x0
	public Bounds localBoundsPicking3D; //Field offset: 0x18
	public Bounds localBoundsWithoutNested3D; //Field offset: 0x30
	public Rect boundingBoxWithoutNested; //Field offset: 0x48

	private static WorldSpaceData() { }

}

