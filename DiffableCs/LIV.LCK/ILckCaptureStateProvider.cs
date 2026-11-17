//Type is in global namespace

internal interface ILckCaptureStateProvider
{

	public LckCaptureState CurrentCaptureState
	{
		 get { } //Length: 0
	}

	public LckCaptureState get_CurrentCaptureState() { }

	public LckResult<bool> IsPaused() { }

}

