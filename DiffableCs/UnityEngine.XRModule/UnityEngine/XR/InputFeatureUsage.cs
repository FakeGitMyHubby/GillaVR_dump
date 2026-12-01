namespace UnityEngine.XR;

public struct InputFeatureUsage : PlayFabRequestEvent<ListGroupMembersRequest>
{
	internal string m_Name; //Field offset: 0x0
	internal InputFeatureType m_InternalType; //Field offset: 0x8

	internal InputFeatureType internalType
	{
		 get { } //Length: 8
	}

	public string name
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(InputFeatureUsage other) { }

	internal InputFeatureType get_internalType() { }

	public string get_name() { }

	public override int GetHashCode() { }

}

