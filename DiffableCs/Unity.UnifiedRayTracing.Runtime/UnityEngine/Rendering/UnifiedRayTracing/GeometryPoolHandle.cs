namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct GeometryPoolHandle : T
{
	public static readonly GeometryPoolHandle Invalid; //Field offset: 0x0
	public int index; //Field offset: 0x0

	public bool valid
	{
		 get { } //Length: 16
	}

	private static GeometryPoolHandle() { }

	public bool Equals(GeometryPoolHandle other) { }

	public bool get_valid() { }

}

