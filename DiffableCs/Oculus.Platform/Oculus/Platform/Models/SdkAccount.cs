namespace Oculus.Platform.Models;

public class SdkAccount
{
	private SdkAccountType <AccountType>k__BackingField; //Field offset: 0x10
	private ulong <UserId>k__BackingField; //Field offset: 0x18

	public SdkAccountType AccountType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong UserId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SdkAccount() { }

	public SdkAccountType get_AccountType() { }

	public ulong get_UserId() { }

	public void set_AccountType(SdkAccountType value) { }

	public void set_UserId(ulong value) { }

	public string ToJson() { }

}

