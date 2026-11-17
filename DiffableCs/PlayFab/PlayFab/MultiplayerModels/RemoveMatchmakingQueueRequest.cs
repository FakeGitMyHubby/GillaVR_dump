namespace PlayFab.MultiplayerModels;

public class RemoveMatchmakingQueueRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string QueueName; //Field offset: 0x20

	public RemoveMatchmakingQueueRequest() { }

}

