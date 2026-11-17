namespace Liv.Lck;

internal class InteractionSystemDetector
{
	[CompilerGenerated]
	private sealed class <Update>d__10 : T, IComparable<Hash128>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckStorageWatcher <>4__this; //Field offset: 0x20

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
		public <Update>d__10(int <>1__state) { }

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

	internal enum InteractionSystem : int
	{
		XRInteractionToolkit = null,
		OculusInteraction = null,
	}

	private static bool _scanned; //Field offset: 0x0
	private static readonly List<InteractionSystem> _detectedSystems; //Field offset: 0x8
	private static readonly string[] _xrInteractionToolkitTypeNames; //Field offset: 0x10
	private static readonly string[] _oculusInteractionTypeNames; //Field offset: 0x18

	private static InteractionSystemDetector() { }

	public InteractionSystemDetector() { }

	private static bool AnyTypeExists(string[] typeNames) { }

	[RuntimeInitializeOnLoadMethod(2)]
	private static void EnsureScanned() { }

	public static IReadOnlyCollection<InteractionSystem> GetAvailableInteractionSystems() { }

	private static bool TypeExists(string fullTypeName) { }

	private static bool TypeExistsInAssembly(string fullTypeName, Assembly assembly) { }

}

