namespace PlayFab.AddonModels;

public class CreateOrUpdateAppleRequest : PlayFabRequestCommon
{
	public Nullable<bool> AllowProduction; //Field offset: 0x18
	public Nullable<bool> AllowSandbox; //Field offset: 0x1A
	public string AppBundleId; //Field offset: 0x20
	public string AppId; //Field offset: 0x28
	public string AppSharedSecret; //Field offset: 0x30
	public Dictionary<string, string> CustomTags; //Field offset: 0x38
	public EntityKey Entity; //Field offset: 0x40
	public Nullable<bool> ErrorIfExists; //Field offset: 0x48
	public Nullable<bool> IgnoreExpirationDate; //Field offset: 0x4A
	public string IssuerId; //Field offset: 0x50
	public string KeyId; //Field offset: 0x58
	public string PrivateKey; //Field offset: 0x60
	public Nullable<bool> RequireSecureAuthentication; //Field offset: 0x68

	public CreateOrUpdateAppleRequest() { }

}

