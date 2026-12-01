namespace Oculus.Platform;

public class ChallengeOptions
{
	public string Description; //Field offset: 0x10
	public Nullable<DateTime> EndDate; //Field offset: 0x18
	public bool IncludeActiveChallenges; //Field offset: 0x28
	public bool IncludeFutureChallenges; //Field offset: 0x29
	public bool IncludePastChallenges; //Field offset: 0x2A
	public string LeaderboardName; //Field offset: 0x30
	public Nullable<DateTime> StartDate; //Field offset: 0x38
	public string Title; //Field offset: 0x48
	public ChallengeViewerFilter ViewerFilter; //Field offset: 0x50
	public ChallengeVisibility Visibility; //Field offset: 0x54

	public ChallengeOptions() { }

	protected override void Finalize() { }

	public void SetDescription(string value) { }

	public void SetEndDate(Nullable<DateTime> value) { }

	public void SetIncludeActiveChallenges(bool value) { }

	public void SetIncludeFutureChallenges(bool value) { }

	public void SetIncludePastChallenges(bool value) { }

	public void SetLeaderboardName(string value) { }

	public void SetStartDate(Nullable<DateTime> value) { }

	public void SetTitle(string value) { }

	public void SetViewerFilter(ChallengeViewerFilter value) { }

	public void SetVisibility(ChallengeVisibility value) { }

	public string ToJson() { }

}

