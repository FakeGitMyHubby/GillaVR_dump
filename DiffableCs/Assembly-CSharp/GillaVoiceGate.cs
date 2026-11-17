//Type is in global namespace

[RequireComponent(typeof(Recorder))]
public class GillaVoiceGate : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Fetching>d__16 : TKey, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaVoiceClient <>4__this; //Field offset: 0x20
		private <>c__DisplayClass16_0 <>8__1; //Field offset: 0x28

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
		public <Fetching>d__16(int <>1__state) { }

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

	private static int dropped; //Field offset: 0x0
	private bool inVoice; //Field offset: 0x20

	public static int Dropped
	{
		 get { } //Length: 72
	}

	public GillaVoiceGate() { }

	public static int get_Dropped() { }

	private void PhotonVoiceCreated(PhotonVoiceCreatedParams p) { }

	private void PhotonVoiceRemoved() { }

	private void Start() { }

	public static T[] Through(T[] frame) { }

}

