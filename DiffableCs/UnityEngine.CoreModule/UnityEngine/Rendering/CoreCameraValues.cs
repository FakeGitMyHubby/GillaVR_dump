namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct CoreCameraValues : AlignOfHelper<UnsafeList<nint>>
{
	private int filterMode; //Field offset: 0x0
	private uint cullingMask; //Field offset: 0x4
	private EntityId instanceID; //Field offset: 0x8

	public bool Equals(CoreCameraValues other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}

