namespace System.Security.Authentication.ExtendedProtection;

public class ExtendedProtectionPolicy : IEqualityComparer<KeyValuePair<Type, XmlRootAttribute>>
{

	public ChannelBinding CustomChannelBinding
	{
		 get { } //Length: 56
	}

	public PolicyEnforcement PolicyEnforcement
	{
		 get { } //Length: 56
	}

	public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement) { }

	protected ExtendedProtectionPolicy(SerializationInfo info, StreamingContext context) { }

	public ChannelBinding get_CustomChannelBinding() { }

	public PolicyEnforcement get_PolicyEnforcement() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override string ToString() { }

}

