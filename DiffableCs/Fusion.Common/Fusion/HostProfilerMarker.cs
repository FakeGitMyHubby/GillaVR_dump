namespace Fusion;

[IsReadOnly]
public struct HostProfilerMarker
{
	private readonly nint _handle; //Field offset: 0x0

	internal HostProfilerMarker(nint handle) { }

	public HostProfilerMarkerScope Begin() { }

	public void End() { }

	public HostProfilerMarkerScope Start() { }

}

