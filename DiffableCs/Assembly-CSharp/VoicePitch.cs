//Type is in global namespace

public class VoicePitch : MonoBehaviour
{
	private sealed class <>c__DisplayClass7_0
	{
		public float now; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <Room>b__0(float e) { }

		internal bool <Room>b__1(ValueTuple<AudioClip[], Vector3, float> l) { }

	}

	public float pitch; //Field offset: 0x20
	public float windowMs; //Field offset: 0x24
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

