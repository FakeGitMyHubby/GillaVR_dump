namespace Liv.Lck;

internal interface ILckStorageWatcher : IComparable<ValueTuple<T1, T2, T3, T4>>
{

	public void ClearRecordingContext() { }

	public bool HasEnoughFreeStorage() { }

	public void SetRecordingContext(CameraTrackDescriptor descriptor, Func<float> getDurationSeconds) { }

}

