namespace Photon.Voice;

public class AudioOutDelayControl
{
	public class VoiceLevelDetectCalibrate`1 : T, ParallelForJobStruct<CullingJob>
	{
		private ILevelMeter <LevelMeter>k__BackingField; //Field offset: 0x0
		private IVoiceDetector <VoiceDetector>k__BackingField; //Field offset: 0x0
		private VoiceDetectorCalibration<T> calibration; //Field offset: 0x0

		public bool IsCalibrating
		{
			 get { } //Length: 36
		}

		public ILevelMeter LevelMeter
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public IVoiceDetector VoiceDetector
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public VoiceLevelDetectCalibrate`1(int samplingRate, int channels) { }

		public void Calibrate(int durationMs, Action<float> onCalibrated = null) { }

		public void Dispose() { }

		public bool get_IsCalibrating() { }

		public ILevelMeter get_LevelMeter() { }

		public IVoiceDetector get_VoiceDetector() { }

		public T[] Process(T[] buf) { }

		private void set_LevelMeter(ILevelMeter value) { }

		private void set_VoiceDetector(IVoiceDetector value) { }

	}


	public AudioOutDelayControl() { }

}

