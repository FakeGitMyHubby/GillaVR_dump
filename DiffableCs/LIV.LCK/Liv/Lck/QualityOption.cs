namespace Liv.Lck;

public struct QualityOption
{
	public string Name; //Field offset: 0x0
	public bool IsDefault; //Field offset: 0x8
	public CameraTrackDescriptor RecordingCameraTrackDescriptor; //Field offset: 0xC
	public CameraTrackDescriptor StreamingCameraTrackDescriptor; //Field offset: 0x20

	public CameraTrackDescriptor CameraTrackDescriptor
	{
		 get { } //Length: 20
	}

	public QualityOption(string name, bool isDefault, CameraTrackDescriptor recordingCameraTrackDescriptor, CameraTrackDescriptor streamingCameraTrackDescriptor) { }

	public CameraTrackDescriptor get_CameraTrackDescriptor() { }

}

