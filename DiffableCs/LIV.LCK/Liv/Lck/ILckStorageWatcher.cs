namespace Liv.Lck;

internal interface ILckStorageWatcher : T
{

	public void ClearRecordingContext() { }

	public bool HasEnoughFreeStorage() { }

	public void SetRecordingContext(CameraTrackDescriptor descriptor, Func<float> getDurationSeconds) { }

}

