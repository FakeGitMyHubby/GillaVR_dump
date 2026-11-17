namespace PlayFab.ClientModels;

public class AcceptTradeRequest : PlayFabRequestCommon
{
	public List<string> AcceptedInventoryInstanceIds; //Field offset: 0x18
	public string OfferingPlayerId; //Field offset: 0x20
	public string TradeId; //Field offset: 0x28

	public AcceptTradeRequest() { }

}

