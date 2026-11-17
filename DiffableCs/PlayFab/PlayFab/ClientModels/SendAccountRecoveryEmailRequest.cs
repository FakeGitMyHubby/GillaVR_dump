namespace PlayFab.ClientModels;

public class SendAccountRecoveryEmailRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Email; //Field offset: 0x20
	public string EmailTemplateId; //Field offset: 0x28
	public string TitleId; //Field offset: 0x30

	public SendAccountRecoveryEmailRequest() { }

}

