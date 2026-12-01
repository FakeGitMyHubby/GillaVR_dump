namespace Oculus.Platform;

public class DeviceNotificationConfig
{
	public string Title; //Field offset: 0x10
	public string Message; //Field offset: 0x18
	public string MediaAttachmentUri; //Field offset: 0x20
	public string Ndid; //Field offset: 0x28
	public bool IsToastOnly; //Field offset: 0x30
	public string AppPackageNameForAppIcon; //Field offset: 0x38
	public ActionDisplayType ActionDisplayType; //Field offset: 0x40
	public string ActionTitle; //Field offset: 0x48
	public ActionIcon ActionIcon; //Field offset: 0x50
	public string ActionAppId; //Field offset: 0x58
	public string ActionPackageName; //Field offset: 0x60
	public string ActionIntentData; //Field offset: 0x68
	public string ActionIntentExtras; //Field offset: 0x70

	public DeviceNotificationConfig() { }

	protected override void Finalize() { }

	public void SetActionAppId(string value) { }

	public void SetActionDisplayType(ActionDisplayType value) { }

	public void SetActionIcon(ActionIcon value) { }

	public void SetActionIntentData(string value) { }

	public void SetActionIntentExtras(string value) { }

	public void SetActionPackageName(string value) { }

	public void SetActionTitle(string value) { }

	public void SetAppPackageNameForAppIcon(string value) { }

	public void SetIsToastOnly(bool value) { }

	public void SetMediaAttachmentUri(string value) { }

	public void SetMessage(string value) { }

	public void SetNdid(string value) { }

	public void SetTitle(string value) { }

	public string ToJson() { }

}

