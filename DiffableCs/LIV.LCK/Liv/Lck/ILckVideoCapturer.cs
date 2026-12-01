namespace Liv.Lck;

internal interface ILckVideoCapturer : List<Vector3>
{

	public bool ForceCaptureAllFrames
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsCapturing
	{
		 get { } //Length: 0
	}

	public bool get_ForceCaptureAllFrames() { }

	public bool get_IsCapturing() { }

	public bool HasCurrentFrameBeenCaptured() { }

	public void set_ForceCaptureAllFrames(bool value) { }

	public void StartCapturing() { }

	public void StopCapturing() { }

}

