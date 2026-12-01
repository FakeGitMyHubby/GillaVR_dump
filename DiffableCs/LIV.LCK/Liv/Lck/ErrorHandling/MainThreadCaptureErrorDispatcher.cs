namespace Liv.Lck.ErrorHandling;

internal class MainThreadCaptureErrorDispatcher : T, List<XRDisplaySubsystem>
{
	private sealed class <DrainErrors>d__10 : T, List<VolumeProfile>, T, List<VolumeStack>, T
	{
		private int <>1__state; //Field offset: 0x10
		private LckCaptureError <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public MainThreadCaptureErrorDispatcher <>4__this; //Field offset: 0x30

		private LckCaptureError System.Collections.Generic.IEnumerator<Liv.Lck.ErrorHandling.LckCaptureError>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public <DrainErrors>d__10(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<LckCaptureError> System.Collections.Generic.IEnumerable<Liv.Lck.ErrorHandling.LckCaptureError>.GetEnumerator() { }

		private LckCaptureError System.Collections.Generic.IEnumerator<Liv.Lck.ErrorHandling.LckCaptureError>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public enum ImageFileFormat : int
	{
		EXR = null,
		JPG = null,
		TGA = null,
		PNG = null,
	}

	private static readonly string _updateCoroutineName; //Field offset: 0x0
	private readonly ILckEventBus _eventBus; //Field offset: 0x10
	private readonly ConcurrentQueue<LckCaptureError> _errorQueue; //Field offset: 0x18
	private bool _isMonitoringErrors; //Field offset: 0x20

	private static MainThreadCaptureErrorDispatcher() { }

	public MainThreadCaptureErrorDispatcher(ILckEventBus eventBus) { }

	public void Dispose() { }

	private IEnumerable<LckCaptureError> DrainErrors() { }

	private void OnEncoderStarted(EncoderStartedEvent encoderStartedEvent) { }

	private void OnEncoderStopped(EncoderStoppedEvent encoderStoppedEvent) { }

	public void PushError(LckCaptureError error) { }

	private void StartMonitoringErrors() { }

	private void StopMonitoringErrors() { }

	private IEnumerator Update() { }

}

