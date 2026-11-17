namespace PlayFab.EconomyModels;

public class Review : PlayFabBaseModel
{
	public Dictionary<string, int> CategoryRatings; //Field offset: 0x10
	public int HelpfulNegative; //Field offset: 0x18
	public int HelpfulPositive; //Field offset: 0x1C
	public bool IsInstalled; //Field offset: 0x20
	public string ItemId; //Field offset: 0x28
	public string ItemVersion; //Field offset: 0x30
	public string Locale; //Field offset: 0x38
	public int Rating; //Field offset: 0x40
	public EntityKey ReviewerEntity; //Field offset: 0x48
	public string ReviewId; //Field offset: 0x50
	public string ReviewText; //Field offset: 0x58
	public DateTime Submitted; //Field offset: 0x60
	public string Title; //Field offset: 0x68

	public Review() { }

}

