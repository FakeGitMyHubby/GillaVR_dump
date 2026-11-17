namespace PlayFab.ClientModels;

public class DeletedPropertyDetails : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public bool WasDeleted; //Field offset: 0x18

	public DeletedPropertyDetails() { }

}

