namespace UnityEngine.XR;

public struct InputDevice : PlayFabRequestEvent<ListMatchmakingQueuesRequest>
{
	private ulong m_DeviceId; //Field offset: 0x0
	private bool m_Initialized; //Field offset: 0x8

	public InputDeviceCharacteristics characteristics
	{
		 get { } //Length: 92
	}

	private ulong deviceId
	{
		 get { } //Length: 24
	}

	public bool isValid
	{
		 get { } //Length: 92
	}

	public string name
	{
		 get { } //Length: 32
	}

	internal InputDevice(ulong deviceId) { }

	private bool CheckValidAndSetDefault(out TException value) { }

	public override bool Equals(object obj) { }

	public bool Equals(InputDevice other) { }

	public InputDeviceCharacteristics get_characteristics() { }

	private ulong get_deviceId() { }

	public bool get_isValid() { }

	public string get_name() { }

	public override int GetHashCode() { }

	private bool IsValidId() { }

	public bool SendHapticImpulse(uint channel, float amplitude, float duration = null) { }

	public bool TryGetFeatureValue(InputFeatureUsage<bool> usage, out bool value) { }

	public bool TryGetFeatureValue(InputFeatureUsage<float> usage, out float value) { }

	public bool TryGetFeatureValue(InputFeatureUsage<Vector2> usage, out Vector2 value) { }

	public bool TryGetFeatureValue(InputFeatureUsage<Vector3> usage, out Vector3 value) { }

	public bool TryGetFeatureValue(InputFeatureUsage<Quaternion> usage, out Quaternion value) { }

}

