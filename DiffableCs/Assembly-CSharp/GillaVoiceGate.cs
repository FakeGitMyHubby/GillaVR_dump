//Type is in global namespace

public class GillaVoiceGate : MonoBehaviour
{
	private sealed class <Fetching>d__21 : T, Func<PlayerRef, PlayerRef>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaVoiceClient client; //Field offset: 0x20
		private <>c__DisplayClass21_0 <>8__1; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Fetching>d__21(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private class KeepFloat : Func<Region, string>, T
	{
		private readonly int rate; //Field offset: 0x10
		private readonly int channels; //Field offset: 0x14
		private readonly Recording to; //Field offset: 0x18

		public KeepFloat(int rate, int channels) { }

		public void Dispose() { }

		public float[] Process(float[] buf) { }

	}

	private class KeepShort : Func<Renderer, ValueTuple<Renderer, Mesh>>, T
	{
		private readonly int rate; //Field offset: 0x10
		private readonly int channels; //Field offset: 0x14
		private readonly Recording to; //Field offset: 0x18
		private float[] f; //Field offset: 0x20

		public KeepShort(int rate, int channels) { }

		public void Dispose() { }

		public short[] Process(short[] buf) { }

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

