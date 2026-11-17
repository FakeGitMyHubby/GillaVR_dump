namespace PlayFab.MultiplayerModels;

public class ListMatchmakingQueuesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18

	public ListMatchmakingQueuesRequest() { }

}

