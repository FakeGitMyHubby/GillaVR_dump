namespace Oculus.Platform.Models;

[Preserve]
public class SdkAccount
{
	[CompilerGenerated]
	private SdkAccountType <AccountType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <UserId>k__BackingField; //Field offset: 0x18

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.SdkAccountType>))]
	[JsonProperty("account_type")]
	[Preserve]
	public SdkAccountType AccountType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("user_id")]
	[Preserve]
	public ulong UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SdkAccount() { }

	[CompilerGenerated]
	public SdkAccountType get_AccountType() { }

	[CompilerGenerated]
	public ulong get_UserId() { }

	[CompilerGenerated]
	public void set_AccountType(SdkAccountType value) { }

	[CompilerGenerated]
	public void set_UserId(ulong value) { }

	public string ToJson() { }

}

