namespace UnityEngine.Audio;

public struct GeneratorInstance : PlayFabRequestEvent<ListFunctionsRequest>
{
	public struct Configuration
	{
		internal Setup Setup; //Field offset: 0x0
		internal Properties Properties; //Field offset: 0x8
		internal DiscreteTime ReportedLength; //Field offset: 0x10
		internal bool IsFinite; //Field offset: 0x18
		internal bool IsRealtime; //Field offset: 0x19
		internal bool HasKnownLength; //Field offset: 0x1A

		public bool isRealtime
		{
			 get { } //Length: 8
		}

		public Nullable<DiscreteTime> length
		{
			 get { } //Length: 112
		}

		internal static long FramesAndSampleRateToDiscreteTimeTicks(long lengthFrames, uint sampleRate) { }

		public bool get_isRealtime() { }

		public Nullable<DiscreteTime> get_length() { }

	}

	public interface ICapabilities
	{

		public bool isFinite
		{
			 get { } //Length: 0
		}

		public bool isRealtime
		{
			 get { } //Length: 0
		}

		public Nullable<DiscreteTime> length
		{
			 get { } //Length: 0
		}

		public bool get_isFinite() { }

		public bool get_isRealtime() { }

		public Nullable<DiscreteTime> get_length() { }

	}

	public struct Properties
	{
		private byte m_Reserved; //Field offset: 0x0

	}

	public delegate SampleFramesHandler
	{

		public SampleFramesHandler(object object, nint method) { }

		public virtual void Invoke(AudioSampleProvider provider, uint sampleFrameCount) { }

	}

	public struct Setup
	{
		public readonly AudioSpeakerMode speakerMode; //Field offset: 0x0
		public readonly int sampleRate; //Field offset: 0x4

	}

	internal readonly ProcessorInstance m_ProcessorInstance; //Field offset: 0x0

	internal GeneratorInstance(GeneratorHeader* header) { }

	public bool Equals(GeneratorInstance other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static ProcessorInstance op_Implicit(in GeneratorInstance generatorInstance) { }

}

