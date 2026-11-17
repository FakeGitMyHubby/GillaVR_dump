namespace PlayFab.MultiplayerModels;

public class PaginationRequest : PlayFabBaseModel
{
	public string ContinuationToken; //Field offset: 0x10
	public Nullable<uint> PageSizeRequested; //Field offset: 0x18

	public PaginationRequest() { }

}

