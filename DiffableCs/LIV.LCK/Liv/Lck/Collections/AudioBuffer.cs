namespace Liv.Lck.Collections;

[DefaultMember("Item")]
public class AudioBuffer
{
	private float[] _buffer; //Field offset: 0x10
	private int _logicalCount; //Field offset: 0x18

	public float[] Buffer
	{
		 get { } //Length: 8
	}

	public int Capacity
	{
		 get { } //Length: 24
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public float Item
	{
		 get { } //Length: 48
	}

	public AudioBuffer(int maxCapacity) { }

	public void Clear() { }

	public float[] get_Buffer() { }

	public int get_Capacity() { }

	public int get_Count() { }

	public float get_Item(int index) { }

	public void OverrideCount(int newCount) { }

	public void PadAudioBuffer(int samplesToPad) { }

	public void SkipAudioSamples(int samplesToSkip) { }

	public bool TryAdd(float value) { }

	public bool TryCopyFrom(float[] source, int sourceIndex, int count) { }

	public bool TryCopyFrom(nint source, int count) { }

	public bool TryCopyFrom(AudioBuffer source) { }

	public bool TryExtendFrom(float[] sourceArray, int sourceIndex, int length) { }

	public bool TryExtendFrom(float[] source) { }

	public bool TryExtendFrom(AudioBuffer source) { }

}

