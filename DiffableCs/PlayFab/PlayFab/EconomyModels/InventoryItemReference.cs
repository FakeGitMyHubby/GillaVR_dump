namespace PlayFab.EconomyModels;

public class InventoryItemReference : PlayFabBaseModel
{
	public AlternateId AlternateId; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public string StackId; //Field offset: 0x20

	public InventoryItemReference() { }

}

