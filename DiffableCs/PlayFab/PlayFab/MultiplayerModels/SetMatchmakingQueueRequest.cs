namespace PlayFab.MultiplayerModels;

public class SetMatchmakingQueueRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public MatchmakingQueueConfig MatchmakingQueue; //Field offset: 0x20

	public SetMatchmakingQueueRequest() { }

}

