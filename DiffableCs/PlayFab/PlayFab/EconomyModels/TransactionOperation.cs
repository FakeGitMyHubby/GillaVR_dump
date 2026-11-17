namespace PlayFab.EconomyModels;

public class TransactionOperation : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public Nullable<double> DurationInSeconds; //Field offset: 0x18
	public string ItemFriendlyId; //Field offset: 0x28
	public string ItemId; //Field offset: 0x30
	public string ItemType; //Field offset: 0x38
	public string StackId; //Field offset: 0x40
	public string Type; //Field offset: 0x48

	public TransactionOperation() { }

}

