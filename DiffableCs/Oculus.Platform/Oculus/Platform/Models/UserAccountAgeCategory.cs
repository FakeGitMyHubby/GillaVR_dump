namespace Oculus.Platform.Models;

[Preserve]
public class UserAccountAgeCategory
{
	[CompilerGenerated]
	private AccountAgeCategory <AgeCategory>k__BackingField; //Field offset: 0x10

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AccountAgeCategory>))]
	[JsonProperty("age_category")]
	[Preserve]
	public AccountAgeCategory AgeCategory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UserAccountAgeCategory() { }

	[CompilerGenerated]
	public AccountAgeCategory get_AgeCategory() { }

	[CompilerGenerated]
	public void set_AgeCategory(AccountAgeCategory value) { }

	public string ToJson() { }

}

