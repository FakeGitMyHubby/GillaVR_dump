namespace Photon.Voice;

public class AudioOutDelayControl
{
	public class VoiceLevelDetectCalibrate`1 : IEnumerator<IProperty<TContainer>>, T
	{
		[CompilerGenerated]
		private ILevelMeter <LevelMeter>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private IVoiceDetector <VoiceDetector>k__BackingField; //Field offset: 0x0
		private VoiceDetectorCalibration<T> calibration; //Field offset: 0x0

		public bool IsCalibrating
		{
			 get { } //Length: 36
		}

		public ILevelMeter LevelMeter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public IVoiceDetector VoiceDetector
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public VoiceLevelDetectCalibrate`1(int samplingRate, int channels) { }

		public void Calibrate(int durationMs, Action<float> onCalibrated = null) { }

		public void Dispose() { }

		public bool get_IsCalibrating() { }

		[CompilerGenerated]
		public ILevelMeter get_LevelMeter() { }

		[CompilerGenerated]
		public IVoiceDetector get_VoiceDetector() { }

		public T[] Process(T[] buf) { }

		[CompilerGenerated]
		private void set_LevelMeter(ILevelMeter value) { }

		[CompilerGenerated]
		private void set_VoiceDetector(IVoiceDetector value) { }

	}


	public AudioOutDelayControl() { }

}

