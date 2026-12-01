namespace Liv.Lck;

internal class LckStorageWatcher : T, List<Vector2>
{
	private sealed class <CopyImageToGalleryWhenReady>d__17 : T, List<UploadInfo>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckPhotoCapture <>4__this; //Field offset: 0x20
		private AutoScope <>7__wrap1; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <CopyImageToGalleryWhenReady>d__17(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private const long DefaultStorageThreshold = null; //Field offset: 0x0
	private const long SafetyBufferBytes = null; //Field offset: 0x0
	private const float PollIntervalInSeconds = null; //Field offset: 0x0
	private readonly ILckEventBus _eventBus; //Field offset: 0x10
	private long _freeSpace; //Field offset: 0x18
	private bool _isRecordingActive; //Field offset: 0x20
	private CameraTrackDescriptor _recordingDescriptor; //Field offset: 0x24
	private Func<float> _getDurationSeconds; //Field offset: 0x38

	public LckStorageWatcher(ILckEventBus eventBus) { }

	private long CalculateEstimatedRecordingSize() { }

	private void CheckStorageSpace() { }

	public void ClearRecordingContext() { }

	public void Dispose() { }

	private long GetAndroidAvailableStorageSpace() { }

	private long GetAvailableStorageSpace() { }

	private long GetCurrentStorageThreshold() { }

	private static bool GetDiskFreeSpaceEx(string lpDirectoryName, out ulong lpFreeBytesAvailable, out ulong lpTotalNumberOfBytes, out ulong lpTotalNumberOfFreeBytes) { }

	public long GetWindowsAvailableStorageSpace() { }

	public bool HasEnoughFreeStorage() { }

	public void SetRecordingContext(CameraTrackDescriptor descriptor, Func<float> getDurationSeconds) { }

	private IEnumerator Update() { }

}

