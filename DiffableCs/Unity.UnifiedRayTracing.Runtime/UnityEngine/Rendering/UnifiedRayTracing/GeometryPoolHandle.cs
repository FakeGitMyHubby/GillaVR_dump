namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct GeometryPoolHandle : IEnumerator<TypeInfo>
{
	public static readonly GeometryPoolHandle Invalid; //Field offset: 0x0
	public int index; //Field offset: 0x0

	public bool valid
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	private static GeometryPoolHandle() { }

	public bool Equals(GeometryPoolHandle other) { }

	[IsReadOnly]
	public bool get_valid() { }

}

