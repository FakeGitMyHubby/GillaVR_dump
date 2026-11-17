namespace Photon.Voice;

public static class AudioUtil
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<double> <>9__0_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal double <.ctor>b__0_0() { }

	}

	public abstract class GeneratorPusher`1 : T, IEnumerator<TElement>, T
	{
		private Timer timer; //Field offset: 0x0
		private Action<T[]> callback; //Field offset: 0x0
		private ObjectFactory<T[], int> bufferFactory; //Field offset: 0x0
		protected long timeSamples; //Field offset: 0x0
		private int bufSamples; //Field offset: 0x0
		[CompilerGenerated]
		private readonly int <Channels>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly int <SamplingRate>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private string <Error>k__BackingField; //Field offset: 0x0

		public int Channels
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public string Error
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int SamplingRate
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public GeneratorPusher`1(int bufSizeMs = null, int samplingRate = null, int channels = null) { }

		public void Dispose() { }

		protected abstract int Gen(T[] buf, long timeSamples) { }

		[CompilerGenerated]
		public int get_Channels() { }

		[CompilerGenerated]
		public string get_Error() { }

		[CompilerGenerated]
		public int get_SamplingRate() { }

		private void OnTimedEvent(object source, ElapsedEventArgs e) { }

		[CompilerGenerated]
		private void set_Error(string value) { }

		public void SetCallback(Action<T[]> callback, ObjectFactory<T[], int> bufferFactory, int optimalFrameSize) { }

	}

	public abstract class GeneratorReader`1 : T, IEnumerator<TValue>, T, IEnumerator<TValue>
	{
		private struct MonoScriptData
		{
			public byte[] FilePathsData; //Field offset: 0x0
			public byte[] TypesData; //Field offset: 0x8
			public int TotalTypes; //Field offset: 0x10
			public int TotalFiles; //Field offset: 0x14
			public bool IsEditorOnly; //Field offset: 0x18

		}

		[CompilerGenerated]
		private readonly int <Channels>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly int <SamplingRate>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private string <Error>k__BackingField; //Field offset: 0x0
		private long timeSamples; //Field offset: 0x0
		private Func<double> clockSec; //Field offset: 0x0

		public int Channels
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public string Error
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int SamplingRate
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public GeneratorReader`1(Func<double> clockSec = null, int samplingRate = null, int channels = null) { }

		public void Dispose() { }

		protected abstract int Gen(T[] buf, long timeSamples) { }

		[CompilerGenerated]
		public int get_Channels() { }

		[CompilerGenerated]
		public string get_Error() { }

		[CompilerGenerated]
		public int get_SamplingRate() { }

		public bool Read(T[] buf) { }

		[CompilerGenerated]
		private void set_Error(string value) { }

	}

	public interface ILevelMeter
	{

		public float AccumAvgPeakAmp
		{
			 get { } //Length: 0
		}

		public float CurrentAvgAmp
		{
			 get { } //Length: 0
		}

		public float CurrentPeakAmp
		{
			 get { } //Length: 0
		}

		public float get_AccumAvgPeakAmp() { }

		public float get_CurrentAvgAmp() { }

		public float get_CurrentPeakAmp() { }

		public void ResetAccumAvgPeakAmp() { }

	}

	public interface IVoiceDetector
	{

		public event Action OnDetected
		{
			[CompilerGenerated]
			 add { } //Length: 0
			[CompilerGenerated]
			 remove { } //Length: 0
		}

		public int ActivityDelayMs
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public bool Detected
		{
			 get { } //Length: 0
		}

		public DateTime DetectedTime
		{
			 get { } //Length: 0
		}

		public bool On
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public float Threshold
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		[CompilerGenerated]
		public void add_OnDetected(Action value) { }

		public int get_ActivityDelayMs() { }

		public bool get_Detected() { }

		public DateTime get_DetectedTime() { }

		public bool get_On() { }

		public float get_Threshold() { }

		[CompilerGenerated]
		public void remove_OnDetected(Action value) { }

		public void set_ActivityDelayMs(int value) { }

		public void set_On(bool value) { }

		public void set_Threshold(float value) { }

	}

	public abstract class LevelMeter`1 : T, IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>>, T
	{
		protected float ampSum; //Field offset: 0x0
		protected float ampPeak; //Field offset: 0x0
		protected int bufferSize; //Field offset: 0x0
		protected float[] prevValues; //Field offset: 0x0
		protected int prevValuesHead; //Field offset: 0x0
		protected float accumAvgPeakAmpSum; //Field offset: 0x0
		protected int accumAvgPeakAmpCount; //Field offset: 0x0
		protected float currentPeakAmp; //Field offset: 0x0
		protected float norm; //Field offset: 0x0

		public float AccumAvgPeakAmp
		{
			 get { } //Length: 40
		}

		public float CurrentAvgAmp
		{
			 get { } //Length: 28
		}

		public float CurrentPeakAmp
		{
			 get { } //Length: 12
			protected set { } //Length: 16
		}

		internal LevelMeter`1(int samplingRate, int numChannels) { }

		public void Dispose() { }

		public float get_AccumAvgPeakAmp() { }

		public float get_CurrentAvgAmp() { }

		public float get_CurrentPeakAmp() { }

		public abstract T[] Process(T[] buf) { }

		public void ResetAccumAvgPeakAmp() { }

		protected void set_CurrentPeakAmp(float value) { }

	}

	public class LevelMeterDummy : IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>>
	{

		public float AccumAvgPeakAmp
		{
			 get { } //Length: 8
		}

		public float CurrentAvgAmp
		{
			 get { } //Length: 8
		}

		public float CurrentPeakAmp
		{
			 get { } //Length: 8
		}

		public LevelMeterDummy() { }

		public float get_AccumAvgPeakAmp() { }

		public float get_CurrentAvgAmp() { }

		public float get_CurrentPeakAmp() { }

		public void ResetAccumAvgPeakAmp() { }

	}

	public class LevelMeterFloat
	{

		public LevelMeterFloat(int samplingRate, int numChannels) { }

		public override float[] Process(float[] buf) { }

	}

	public class LevelMeterShort
	{

		public LevelMeterShort(int samplingRate, int numChannels) { }

		public override short[] Process(short[] buf) { }

	}

	public class Resampler`1 : IEnumerator<TValue>, T
	{
		protected T[] frameResampled; //Field offset: 0x0
		private int channels; //Field offset: 0x0

		public Resampler`1(int dstSize, int channels) { }

		public void Dispose() { }

		public T[] Process(T[] buf) { }

	}

	public class TempoUp`1
	{
		private readonly int sizeofT; //Field offset: 0x0
		private int channels; //Field offset: 0x0
		private int skipGroup; //Field offset: 0x0
		private int skipFactor; //Field offset: 0x0
		private int sign; //Field offset: 0x0
		private int waveCnt; //Field offset: 0x0
		private bool skipping; //Field offset: 0x0

		public TempoUp`1() { }

		public void Begin(int channels, int changePerc, int skipGroup) { }

		public int End(T[] s) { }

		public int endFloat(float[] s) { }

		public int endShort(short[] s) { }

		public int Process(T[] s, T[] d) { }

		private int processFloat(float[] s, float[] d) { }

		private int processShort(short[] s, short[] d) { }

	}

	public class ToneAudioPusher`1
	{
		private double k; //Field offset: 0x0

		public ToneAudioPusher`1(int frequency = null, int bufSizeMs = null, int samplingRate = null, int channels = null) { }

		protected override int Gen(T[] buf, long timeSamples) { }

	}

	public class ToneAudioReader`1
	{
		private double k; //Field offset: 0x0

		public ToneAudioReader`1(Func<double> clockSec = null, double frequency = null, int samplingRate = null, int channels = null) { }

		protected override int Gen(T[] buf, long timeSamples) { }

	}

	public abstract class VoiceDetector`1 : T, IEnumerator<IProperty<TContainer>>, T
	{
		[CompilerGenerated]
		private bool <On>k__BackingField; //Field offset: 0x0
		protected float norm; //Field offset: 0x0
		protected float threshold; //Field offset: 0x0
		private bool detected; //Field offset: 0x0
		[CompilerGenerated]
		private DateTime <DetectedTime>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Action OnDetected; //Field offset: 0x0
		protected int activityDelay; //Field offset: 0x0
		protected int autoSilenceCounter; //Field offset: 0x0
		protected int valuesCountPerSec; //Field offset: 0x0
		protected int activityDelayValuesCount; //Field offset: 0x0

		public event Action OnDetected
		{
			[CompilerGenerated]
			 add { } //Length: 156
			[CompilerGenerated]
			 remove { } //Length: 156
		}

		public int ActivityDelayMs
		{
			 get { } //Length: 8
			 set { } //Length: 44
		}

		public bool Detected
		{
			 get { } //Length: 8
			protected set { } //Length: 152
		}

		public DateTime DetectedTime
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public bool On
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public float Threshold
		{
			 get { } //Length: 12
			 set { } //Length: 16
		}

		internal VoiceDetector`1(int samplingRate, int numChannels) { }

		[CompilerGenerated]
		public void add_OnDetected(Action value) { }

		public void Dispose() { }

		public int get_ActivityDelayMs() { }

		public bool get_Detected() { }

		[CompilerGenerated]
		public DateTime get_DetectedTime() { }

		[CompilerGenerated]
		public bool get_On() { }

		public float get_Threshold() { }

		public abstract T[] Process(T[] buf) { }

		[CompilerGenerated]
		public void remove_OnDetected(Action value) { }

		public void set_ActivityDelayMs(int value) { }

		protected void set_Detected(bool value) { }

		[CompilerGenerated]
		private void set_DetectedTime(DateTime value) { }

		[CompilerGenerated]
		public void set_On(bool value) { }

		public void set_Threshold(float value) { }

	}

	public class VoiceDetectorCalibration`1 : IEnumerator<IGrouping<TKey, TElement>>, T
	{
		private IVoiceDetector voiceDetector; //Field offset: 0x0
		private ILevelMeter levelMeter; //Field offset: 0x0
		private int valuesPerSec; //Field offset: 0x0
		protected int calibrateCount; //Field offset: 0x0
		private Action<float> onCalibrated; //Field offset: 0x0

		public bool IsCalibrating
		{
			 get { } //Length: 16
		}

		public VoiceDetectorCalibration`1(IVoiceDetector voiceDetector, ILevelMeter levelMeter, int samplingRate, int channels) { }

		public void Calibrate(int durationMs, Action<float> onCalibrated = null) { }

		public void Dispose() { }

		public bool get_IsCalibrating() { }

		public T[] Process(T[] buf) { }

	}

	public class VoiceDetectorDummy : IEnumerator<IGrouping<TKey, TElement>>
	{
		[CompilerGenerated]
		private DateTime <DetectedTime>k__BackingField; //Field offset: 0x10

		public event Action OnDetected
		{
			 add { } //Length: 4
			 remove { } //Length: 4
		}

		public int ActivityDelayMs
		{
			 get { } //Length: 8
			 set { } //Length: 4
		}

		public bool Detected
		{
			 get { } //Length: 8
		}

		public DateTime DetectedTime
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public bool On
		{
			 get { } //Length: 8
			 set { } //Length: 4
		}

		public float Threshold
		{
			 get { } //Length: 8
			 set { } //Length: 4
		}

		public VoiceDetectorDummy() { }

		public void add_OnDetected(Action value) { }

		public int get_ActivityDelayMs() { }

		public bool get_Detected() { }

		[CompilerGenerated]
		public DateTime get_DetectedTime() { }

		public bool get_On() { }

		public float get_Threshold() { }

		public void remove_OnDetected(Action value) { }

		public void set_ActivityDelayMs(int value) { }

		[CompilerGenerated]
		private void set_DetectedTime(DateTime value) { }

		public void set_On(bool value) { }

		public void set_Threshold(float value) { }

	}

	public class VoiceDetectorFloat
	{

		public VoiceDetectorFloat(int samplingRate, int numChannels) { }

		public override float[] Process(float[] buffer) { }

	}

	public class VoiceDetectorShort
	{

		public VoiceDetectorShort(int samplingRate, int numChannels) { }

		public override short[] Process(short[] buffer) { }

	}

	public class WaveformAudioPusher`1
	{
		[CompilerGenerated]
		private T[] <Waveform>k__BackingField; //Field offset: 0x0

		public T[] Waveform
		{
			[CompilerGenerated]
			private get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public WaveformAudioPusher`1(int bufSizeMs = null, int samplingRate = null, int channels = null) { }

		protected override int Gen(T[] buf, long timeSamples) { }

		[CompilerGenerated]
		private T[] get_Waveform() { }

		[CompilerGenerated]
		public void set_Waveform(T[] value) { }

	}

	public class WaveformAudioReader`1
	{
		[CompilerGenerated]
		private T[] <Waveform>k__BackingField; //Field offset: 0x0

		public T[] Waveform
		{
			[CompilerGenerated]
			private get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public WaveformAudioReader`1(Func<double> clockSec = null, int samplingRate = null, int channels = null) { }

		protected override int Gen(T[] buf, long timeSamples) { }

		[CompilerGenerated]
		private T[] get_Waveform() { }

		[CompilerGenerated]
		public void set_Waveform(T[] value) { }

	}


	public static void Convert(float[] src, short[] dst, int dstCount) { }

	public static void Convert(short[] src, float[] dst, int dstCount) { }

	public static void ForceToStereo(T[] src, T[] dst, int srcChannels) { }

	public static void Resample(T[] src, T[] dst, int dstCount, int channels) { }

	public static void Resample(T[] src, int srcOffset, int srcCount, T[] dst, int dstOffset, int dstCount, int channels) { }

	public static void Resample(T[] src, int srcOffset, int srcCount, int srcChannels, T[] dst, int dstOffset, int dstCount, int dstChannels) { }

	public static void ResampleAndConvert(short[] src, float[] dst, int dstCount, int channels) { }

	public static void ResampleAndConvert(float[] src, short[] dst, int dstCount, int channels) { }

	public static int ToneToBuf(T[] buf, long timeSamples, int channels, double amp, double k, double phaseMod = null) { }

	public static int ToneToBuf(T[] buf, int offset, int length, long timeSamples, int channels, double amp, double k, double phaseMod = null) { }

	internal static string tostr(T[] x, int lim = null) { }

	public static int WaveformToBuf(T[] buf, T[] waveform, long timePos) { }

}

