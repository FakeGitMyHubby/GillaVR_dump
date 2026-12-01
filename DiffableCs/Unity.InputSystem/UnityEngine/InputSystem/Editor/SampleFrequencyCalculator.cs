namespace UnityEngine.InputSystem.Editor;

internal struct SampleFrequencyCalculator
{
	private double m_LastUpdateTime; //Field offset: 0x0
	private int m_SampleCount; //Field offset: 0x8
	private float <targetFrequency>k__BackingField; //Field offset: 0xC
	private float <frequency>k__BackingField; //Field offset: 0x10

	public float frequency
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float targetFrequency
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public SampleFrequencyCalculator(float targetFrequency, double realtimeSinceStartup) { }

	public float get_frequency() { }

	public float get_targetFrequency() { }

	public void ProcessSample(InputEventPtr eventPtr) { }

	private void set_frequency(float value) { }

	private void set_targetFrequency(float value) { }

	public bool Update() { }

	public bool Update(double realtimeSinceStartup) { }

}

