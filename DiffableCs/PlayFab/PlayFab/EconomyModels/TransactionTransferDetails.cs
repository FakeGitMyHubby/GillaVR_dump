namespace PlayFab.EconomyModels;

public class TransactionTransferDetails : PlayFabBaseModel
{
	public string GivingCollectionId; //Field offset: 0x10
	public EntityKey GivingEntity; //Field offset: 0x18
	public string ReceivingCollectionId; //Field offset: 0x20
	public EntityKey ReceivingEntity; //Field offset: 0x28
	public string TransferId; //Field offset: 0x30

	public TransactionTransferDetails() { }

}

