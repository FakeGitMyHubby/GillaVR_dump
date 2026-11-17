namespace PlayFab.ProgressionModels;

public class LeaderboardColumn : PlayFabBaseModel
{
	public LinkedStatisticColumn LinkedStatisticColumn; //Field offset: 0x10
	public string Name; //Field offset: 0x18
	public LeaderboardSortDirection SortDirection; //Field offset: 0x20

	public LeaderboardColumn() { }

}

