namespace PlayFab.MultiplayerModels;

public class BuildSelectionCriterion : PlayFabBaseModel
{
	public Dictionary<string, uint> BuildWeightDistribution; //Field offset: 0x10

	public BuildSelectionCriterion() { }

}

