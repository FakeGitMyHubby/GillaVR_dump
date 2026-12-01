namespace UnityEngine.InputSystem.XInput;

public interface IXboxOneRumble : T, IEquatable<uint3>
{

	public void SetMotorSpeeds(float lowFrequency, float highFrequency, float leftTrigger, float rightTrigger) { }

}

