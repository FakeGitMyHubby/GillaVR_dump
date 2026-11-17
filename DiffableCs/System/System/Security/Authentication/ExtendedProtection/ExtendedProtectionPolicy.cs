namespace System.Security.Authentication.ExtendedProtection;

[MonoTODO]
[TypeConverter(typeof(ExtendedProtectionPolicyTypeConverter))]
public class ExtendedProtectionPolicy : TValue
{

	public ChannelBinding CustomChannelBinding
	{
		 get { } //Length: 56
	}

	public PolicyEnforcement PolicyEnforcement
	{
		 get { } //Length: 56
	}

	[MonoTODO("Not implemented.")]
	public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement) { }

	protected ExtendedProtectionPolicy(SerializationInfo info, StreamingContext context) { }

	public ChannelBinding get_CustomChannelBinding() { }

	public PolicyEnforcement get_PolicyEnforcement() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[MonoTODO]
	public override string ToString() { }

}

