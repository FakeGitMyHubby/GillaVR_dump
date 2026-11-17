namespace PlayFab.MultiplayerModels;

public class Schedule : PlayFabBaseModel
{
	public string Description; //Field offset: 0x10
	public DateTime EndTime; //Field offset: 0x18
	public bool IsDisabled; //Field offset: 0x20
	public bool IsRecurringWeekly; //Field offset: 0x21
	public DateTime StartTime; //Field offset: 0x28
	public int TargetStandby; //Field offset: 0x30

	public Schedule() { }

}

