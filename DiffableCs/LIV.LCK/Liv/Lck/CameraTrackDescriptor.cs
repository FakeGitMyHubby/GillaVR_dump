namespace Liv.Lck;

public struct CameraTrackDescriptor
{
	public CameraResolutionDescriptor CameraResolutionDescriptor; //Field offset: 0x0
	public uint Bitrate; //Field offset: 0x8
	public uint Framerate; //Field offset: 0xC
	public uint AudioBitrate; //Field offset: 0x10

	public CameraTrackDescriptor(CameraResolutionDescriptor cameraResolutionDescriptor, uint bitrate = null, uint framerate = null, uint audioBitrate = null) { }

}

