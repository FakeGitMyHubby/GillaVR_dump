namespace PlayFab.SharedModels;

public class PlayFabResultCommon : PlayFabBaseModel
{
	public PlayFabRequestCommon Request; //Field offset: 0x10
	public object CustomData; //Field offset: 0x18

	public PlayFabResultCommon() { }

}

