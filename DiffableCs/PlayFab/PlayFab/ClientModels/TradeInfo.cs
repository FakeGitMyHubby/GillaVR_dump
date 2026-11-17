namespace PlayFab.ClientModels;

public class TradeInfo : PlayFabBaseModel
{
	public List<string> AcceptedInventoryInstanceIds; //Field offset: 0x10
	public string AcceptedPlayerId; //Field offset: 0x18
	public List<string> AllowedPlayerIds; //Field offset: 0x20
	public Nullable<DateTime> CancelledAt; //Field offset: 0x28
	public Nullable<DateTime> FilledAt; //Field offset: 0x38
	public Nullable<DateTime> InvalidatedAt; //Field offset: 0x48
	public List<string> OfferedCatalogItemIds; //Field offset: 0x58
	public List<string> OfferedInventoryInstanceIds; //Field offset: 0x60
	public string OfferingPlayerId; //Field offset: 0x68
	public Nullable<DateTime> OpenedAt; //Field offset: 0x70
	public List<string> RequestedCatalogItemIds; //Field offset: 0x80
	public Nullable<TradeStatus> Status; //Field offset: 0x88
	public string TradeId; //Field offset: 0x90

	public TradeInfo() { }

}

