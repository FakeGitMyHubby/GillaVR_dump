namespace PlayFab.EconomyModels;

public class Rating : PlayFabBaseModel
{
	public Nullable<float> Average; //Field offset: 0x10
	public Nullable<int> Count1Star; //Field offset: 0x18
	public Nullable<int> Count2Star; //Field offset: 0x20
	public Nullable<int> Count3Star; //Field offset: 0x28
	public Nullable<int> Count4Star; //Field offset: 0x30
	public Nullable<int> Count5Star; //Field offset: 0x38
	public Nullable<int> TotalCount; //Field offset: 0x40

	public Rating() { }

}

