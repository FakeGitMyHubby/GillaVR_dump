//Type is in global namespace

public class VoicePitch : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public float now; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <Room>b__0(float e) { }

		internal bool <Room>b__1(ValueTuple<AudioClip[], Vector3, float> l) { }

	}

	private const int MaxChannels = null; //Field offset: 0x0
	private const float FadeMs = null; //Field offset: 0x0
	private const float NoShift = null; //Field offset: 0x0
	[Range(0.5, 2)]
	[Tooltip("Voice pitch: 1 = normal, 0.7 = deep monster, 1.5 = squeaky. Set it every frame from the main thread; changes glide in, speed never changes.")]
	public float pitch; //Field offset: 0x20
	[Range(30, 80)]
	[Tooltip("Length of each read head's fade window in milliseconds. Longer is smoother on deep voices but more echo-y; 50 suits speech.")]
	public float windowMs; //Field offset: 0x24
	[Range(20, 200)]
	[Tooltip("Roughly how long a pitch change takes to settle, in milliseconds.")]
	public float glideMs; //Field offset: 0x28
	private Line line; //Field offset: 0x30
	private bool resetPending; //Field offset: 0x38

	public VoicePitch() { }

	private void AudioConfigChanged(bool deviceWasChanged) { }

	private void Build() { }

	private void OnAudioFilterRead(float[] data, int channels) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

}

