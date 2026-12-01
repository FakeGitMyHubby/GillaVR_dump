namespace UnityEngine.InputSystem.Haptics;

internal struct DualMotorRumble
{
	private float <lowFrequencyMotorSpeed>k__BackingField; //Field offset: 0x0
	private float <highFrequencyMotorSpeed>k__BackingField; //Field offset: 0x4

	public float highFrequencyMotorSpeed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool isRumbling
	{
		 get { } //Length: 176
	}

	public float lowFrequencyMotorSpeed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float get_highFrequencyMotorSpeed() { }

	public bool get_isRumbling() { }

	public float get_lowFrequencyMotorSpeed() { }

	public void PauseHaptics(InputDevice device) { }

	public void ResetHaptics(InputDevice device) { }

	public void ResumeHaptics(InputDevice device) { }

	private void set_highFrequencyMotorSpeed(float value) { }

	private void set_lowFrequencyMotorSpeed(float value) { }

	public void SetMotorSpeeds(InputDevice device, float lowFrequency, float highFrequency) { }

}

