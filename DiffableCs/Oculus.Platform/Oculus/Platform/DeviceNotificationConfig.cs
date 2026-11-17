namespace Oculus.Platform;

[Preserve]
public class DeviceNotificationConfig
{
	[JsonProperty("title")]
	[Preserve]
	public string Title; //Field offset: 0x10
	[JsonProperty("message")]
	[Preserve]
	public string Message; //Field offset: 0x18
	[JsonProperty("media_attachment_uri")]
	[Preserve]
	public string MediaAttachmentUri; //Field offset: 0x20
	[JsonProperty("ndid")]
	[Preserve]
	public string Ndid; //Field offset: 0x28
	[JsonProperty("is_toast_only")]
	[Preserve]
	public bool IsToastOnly; //Field offset: 0x30
	[JsonProperty("app_package_name_for_app_icon")]
	[Preserve]
	public string AppPackageNameForAppIcon; //Field offset: 0x38
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ActionDisplayType>))]
	[JsonProperty("action_display_type")]
	[Preserve]
	public ActionDisplayType ActionDisplayType; //Field offset: 0x40
	[JsonProperty("action_title")]
	[Preserve]
	public string ActionTitle; //Field offset: 0x48
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ActionIcon>))]
	[JsonProperty("action_icon")]
	[Preserve]
	public ActionIcon ActionIcon; //Field offset: 0x50
	[JsonProperty("action_app_id")]
	[Preserve]
	public string ActionAppId; //Field offset: 0x58
	[JsonProperty("action_package_name")]
	[Preserve]
	public string ActionPackageName; //Field offset: 0x60
	[JsonProperty("action_intent_data")]
	[Preserve]
	public string ActionIntentData; //Field offset: 0x68
	[JsonProperty("action_intent_extras")]
	[Preserve]
	public string ActionIntentExtras; //Field offset: 0x70

	[Preserve]
	public DeviceNotificationConfig() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetActionAppId(string value) { }

	[Preserve]
	public void SetActionDisplayType(ActionDisplayType value) { }

	[Preserve]
	public void SetActionIcon(ActionIcon value) { }

	[Preserve]
	public void SetActionIntentData(string value) { }

	[Preserve]
	public void SetActionIntentExtras(string value) { }

	[Preserve]
	public void SetActionPackageName(string value) { }

	[Preserve]
	public void SetActionTitle(string value) { }

	[Preserve]
	public void SetAppPackageNameForAppIcon(string value) { }

	[Preserve]
	public void SetIsToastOnly(bool value) { }

	[Preserve]
	public void SetMediaAttachmentUri(string value) { }

	[Preserve]
	public void SetMessage(string value) { }

	[Preserve]
	public void SetNdid(string value) { }

	[Preserve]
	public void SetTitle(string value) { }

	public string ToJson() { }

}

