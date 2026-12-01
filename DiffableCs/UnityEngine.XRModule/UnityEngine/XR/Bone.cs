namespace UnityEngine.XR;

public struct Bone : T
{
	private ulong m_DeviceId; //Field offset: 0x0
	private uint m_FeatureIndex; //Field offset: 0x8

	internal ulong deviceId
	{
		 get { } //Length: 8
	}

	internal uint featureIndex
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(Bone other) { }

	internal ulong get_deviceId() { }

	internal uint get_featureIndex() { }

	public override int GetHashCode() { }

}

