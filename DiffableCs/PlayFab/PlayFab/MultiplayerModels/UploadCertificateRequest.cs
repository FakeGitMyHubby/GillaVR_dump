namespace PlayFab.MultiplayerModels;

public class UploadCertificateRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> ForceUpdate; //Field offset: 0x20
	public Certificate GameCertificate; //Field offset: 0x28

	public UploadCertificateRequest() { }

}

