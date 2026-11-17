namespace PlayFab.ClientModels;

public class AdPlacementDetails : PlayFabBaseModel
{
	public string PlacementId; //Field offset: 0x10
	public string PlacementName; //Field offset: 0x18
	public Nullable<int> PlacementViewsRemaining; //Field offset: 0x20
	public Nullable<double> PlacementViewsResetMinutes; //Field offset: 0x28
	public string RewardAssetUrl; //Field offset: 0x38
	public string RewardDescription; //Field offset: 0x40
	public string RewardId; //Field offset: 0x48
	public string RewardName; //Field offset: 0x50

	public AdPlacementDetails() { }

}

