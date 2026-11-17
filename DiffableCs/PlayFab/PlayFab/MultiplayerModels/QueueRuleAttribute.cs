namespace PlayFab.MultiplayerModels;

public class QueueRuleAttribute : PlayFabBaseModel
{
	public string Path; //Field offset: 0x10
	public AttributeSource Source; //Field offset: 0x18

	public QueueRuleAttribute() { }

}

