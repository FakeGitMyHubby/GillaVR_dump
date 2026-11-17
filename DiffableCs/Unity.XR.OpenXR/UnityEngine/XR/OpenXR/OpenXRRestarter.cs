namespace UnityEngine.XR.OpenXR;

internal class OpenXRRestarter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OpenXRFeature, bool> <>9__35_0; //Field offset: 0x8
		public static Func<OpenXRFeature, int> <>9__35_1; //Field offset: 0x10
		public static Func<OpenXRFeature, string> <>9__35_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <InitializeInternal>b__35_0(OpenXRFeature f) { }

		internal int <InitializeInternal>b__35_1(OpenXRFeature f) { }

		internal string <InitializeInternal>b__35_2(OpenXRFeature f) { }

	}

	[CompilerGenerated]
	private sealed class <PauseAndRetryInitializationCoroutine>d__35 : T, IComparable<FixedList32Bytes<T>>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenXRRestarter <>4__this; //Field offset: 0x20
		public float pauseTimeInSeconds; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <PauseAndRetryInitializationCoroutine>d__35(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <PauseAndShutdownAndRestartCoroutine>d__34 : IComparable<FixedList32Bytes<T>>, T, IComparable<FixedList32Bytes<T>>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenXRRestarter <>4__this; //Field offset: 0x20
		public float pauseTimeInSeconds; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <PauseAndShutdownAndRestartCoroutine>d__34(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static OpenXRRestarter s_Instance; //Field offset: 0x0
	private static int m_pauseAndRestartCoroutineCount; //Field offset: 0x8
	private static int m_pauseAndRestartAttempts; //Field offset: 0xC
	[CompilerGenerated]
	private static float <TimeBetweenRestartAttempts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <DisableApplicationQuit>k__BackingField; //Field offset: 0x14
	internal Action onAfterRestart; //Field offset: 0x20
	internal Action onAfterShutdown; //Field offset: 0x28
	internal Action onQuit; //Field offset: 0x30
	internal Action onAfterCoroutine; //Field offset: 0x38
	internal Action onAfterSuccessfulRestart; //Field offset: 0x40
	private Coroutine m_Coroutine; //Field offset: 0x48
	private Object m_PauseAndRestartCoroutineCountLock; //Field offset: 0x50

	internal static bool DisableApplicationQuit
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	public static OpenXRRestarter Instance
	{
		 get { } //Length: 452
	}

	public bool isRunning
	{
		 get { } //Length: 16
	}

	public static int PauseAndRestartAttempts
	{
		 get { } //Length: 88
	}

	internal static int PauseAndRestartCoroutineCount
	{
		 get { } //Length: 88
	}

	public static float TimeBetweenRestartAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 100
	}

	private static OpenXRRestarter() { }

	public OpenXRRestarter() { }

	private void DecrementPauseAndRestartCoroutineCount() { }

	[CompilerGenerated]
	internal static bool get_DisableApplicationQuit() { }

	public static OpenXRRestarter get_Instance() { }

	public bool get_isRunning() { }

	public static int get_PauseAndRestartAttempts() { }

	internal static int get_PauseAndRestartCoroutineCount() { }

	[CompilerGenerated]
	public static float get_TimeBetweenRestartAttempts() { }

	private void IncrementPauseAndRestartCoroutineCount() { }

	public void PauseAndRetryInitialization() { }

	[IteratorStateMachine(typeof(<PauseAndRetryInitializationCoroutine>d__35))]
	private IEnumerator PauseAndRetryInitializationCoroutine(float pauseTimeInSeconds) { }

	public void PauseAndShutdownAndRestart() { }

	[IteratorStateMachine(typeof(<PauseAndShutdownAndRestartCoroutine>d__34))]
	private IEnumerator PauseAndShutdownAndRestartCoroutine(float pauseTimeInSeconds) { }

	public void ResetCallbacks() { }

	[IteratorStateMachine(typeof(<RestartCoroutine>d__36))]
	private IEnumerator RestartCoroutine(bool shouldRestart, bool shouldShutdown) { }

	[CompilerGenerated]
	internal static void set_DisableApplicationQuit(bool value) { }

	[CompilerGenerated]
	public static void set_TimeBetweenRestartAttempts(float value) { }

	public void Shutdown() { }

	public void ShutdownAndRestart() { }

}

