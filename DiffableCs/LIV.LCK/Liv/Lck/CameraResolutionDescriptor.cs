namespace Liv.Lck;

public struct CameraResolutionDescriptor
{
	public uint Width; //Field offset: 0x0
	public uint Height; //Field offset: 0x4

	public CameraResolutionDescriptor(uint width = null, uint height = null) { }

	public CameraResolutionDescriptor GetResolutionInOrientation(LckCameraOrientation orientation) { }

	public bool IsValid() { }

}

