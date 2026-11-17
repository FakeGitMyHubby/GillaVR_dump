namespace PlayFab.CloudScriptModels;

public class PostFunctionResultForPlayerTriggeredActionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public ExecuteFunctionResult FunctionResult; //Field offset: 0x20
	public PlayerProfileModel PlayerProfile; //Field offset: 0x28
	public PlayStreamEventEnvelopeModel PlayStreamEventEnvelope; //Field offset: 0x30

	public PostFunctionResultForPlayerTriggeredActionRequest() { }

}

