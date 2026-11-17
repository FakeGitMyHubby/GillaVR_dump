namespace Liv.Lck.ErrorHandling;

internal class MainThreadCaptureErrorDispatcher : IComparable<AllocatorHandle>, T
{
	[CompilerGenerated]
	private sealed class <DrainErrors>d__10 : IComparable<uint>, T, IComparable<ulong>, T, IComparable<ValueTuple>
	{
		private int <>1__state; //Field offset: 0x10
		private LckCaptureError <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public MainThreadCaptureErrorDispatcher <>4__this; //Field offset: 0x30

		private LckCaptureError System.Collections.Generic.IEnumerator<Liv.Lck.ErrorHandling.LckCaptureError>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <DrainErrors>d__10(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<LckCaptureError> System.Collections.Generic.IEnumerable<Liv.Lck.ErrorHandling.LckCaptureError>.GetEnumerator() { }

		[DebuggerHidden]
		private LckCaptureError System.Collections.Generic.IEnumerator<Liv.Lck.ErrorHandling.LckCaptureError>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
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

	[Preserve]
	public MainThreadCaptureErrorDispatcher(ILckEventBus eventBus) { }

	public void Dispose() { }

	[IteratorStateMachine(typeof(<DrainErrors>d__10))]
	private IEnumerable<LckCaptureError> DrainErrors() { }

	private void OnEncoderStarted(EncoderStartedEvent encoderStartedEvent) { }

	private void OnEncoderStopped(EncoderStoppedEvent encoderStoppedEvent) { }

	public void PushError(LckCaptureError error) { }

	private void StartMonitoringErrors() { }

	private void StopMonitoringErrors() { }

	[IteratorStateMachine(typeof(<Update>d__11))]
	private IEnumerator Update() { }

}

