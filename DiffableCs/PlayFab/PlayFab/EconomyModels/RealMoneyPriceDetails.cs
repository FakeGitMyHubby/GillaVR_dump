namespace PlayFab.EconomyModels;

public class RealMoneyPriceDetails : PlayFabBaseModel
{
	public Dictionary<string, int> AppleAppStorePrices; //Field offset: 0x10
	public Dictionary<string, int> GooglePlayPrices; //Field offset: 0x18
	public Dictionary<string, int> MicrosoftStorePrices; //Field offset: 0x20
	public Dictionary<string, int> NintendoEShopPrices; //Field offset: 0x28
	public Dictionary<string, int> PlayStationStorePrices; //Field offset: 0x30
	public Dictionary<string, int> SteamPrices; //Field offset: 0x38

	public RealMoneyPriceDetails() { }

}

