namespace PlayFab.ClientModels;

public class GetPlayerTradesResponse : PlayFabResultCommon
{
	public List<TradeInfo> AcceptedTrades; //Field offset: 0x20
	public List<TradeInfo> OpenedTrades; //Field offset: 0x28

	public GetPlayerTradesResponse() { }

}

