namespace UnityEngine.Rendering;

public class ProfilingSampler
{
	private CustomSampler <sampler>k__BackingField; //Field offset: 0x10
	private CustomSampler <inlineSampler>k__BackingField; //Field offset: 0x18
	private string <name>k__BackingField; //Field offset: 0x20
	private Recorder m_Recorder; //Field offset: 0x28
	private Recorder m_InlineRecorder; //Field offset: 0x30

	public float cpuElapsedTime
	{
		 get { } //Length: 76
	}

	public int cpuSampleCount
	{
		 get { } //Length: 64
	}

	public bool enableRecording
	{
		 set { } //Length: 68
	}

	public float gpuElapsedTime
	{
		 get { } //Length: 76
	}

	public int gpuSampleCount
	{
		 get { } //Length: 64
	}

	public float inlineCpuElapsedTime
	{
		 get { } //Length: 76
	}

	public int inlineCpuSampleCount
	{
		 get { } //Length: 64
	}

	internal CustomSampler inlineSampler
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string name
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal CustomSampler sampler
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private ProfilingSampler() { }

	public ProfilingSampler(string name) { }

	public void Begin(CommandBuffer cmd) { }

	public void End(CommandBuffer cmd) { }

	public static ProfilingSampler Get(T marker) { }

	public float get_cpuElapsedTime() { }

	public int get_cpuSampleCount() { }

	public float get_gpuElapsedTime() { }

	public int get_gpuSampleCount() { }

	public float get_inlineCpuElapsedTime() { }

	public int get_inlineCpuSampleCount() { }

	internal CustomSampler get_inlineSampler() { }

	public string get_name() { }

	internal CustomSampler get_sampler() { }

	internal bool IsValid() { }

	public void set_enableRecording(bool value) { }

	private void set_inlineSampler(CustomSampler value) { }

	private void set_name(string value) { }

	private void set_sampler(CustomSampler value) { }

}

