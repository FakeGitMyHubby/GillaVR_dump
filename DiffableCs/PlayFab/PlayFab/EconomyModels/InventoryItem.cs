namespace PlayFab.EconomyModels;

public class InventoryItem : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public object DisplayProperties; //Field offset: 0x18
	public Nullable<DateTime> ExpirationDate; //Field offset: 0x20
	public string Id; //Field offset: 0x30
	public string StackId; //Field offset: 0x38
	public Nullable<DateTime> StartDate; //Field offset: 0x40
	public string Type; //Field offset: 0x50

	public InventoryItem() { }

}

