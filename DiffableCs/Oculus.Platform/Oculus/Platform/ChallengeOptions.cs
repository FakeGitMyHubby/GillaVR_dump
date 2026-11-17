namespace Oculus.Platform;

[Preserve]
public class ChallengeOptions
{
	[JsonProperty("description")]
	[Preserve]
	public string Description; //Field offset: 0x10
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("end_date")]
	[Preserve]
	public Nullable<DateTime> EndDate; //Field offset: 0x18
	[JsonProperty("include_active_challenges")]
	[Preserve]
	public bool IncludeActiveChallenges; //Field offset: 0x28
	[JsonProperty("include_future_challenges")]
	[Preserve]
	public bool IncludeFutureChallenges; //Field offset: 0x29
	[JsonProperty("include_past_challenges")]
	[Preserve]
	public bool IncludePastChallenges; //Field offset: 0x2A
	[JsonProperty("leaderboard_name")]
	[Preserve]
	public string LeaderboardName; //Field offset: 0x30
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("start_date")]
	[Preserve]
	public Nullable<DateTime> StartDate; //Field offset: 0x38
	[JsonProperty("title")]
	[Preserve]
	public string Title; //Field offset: 0x48
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ChallengeViewerFilter>))]
	[JsonProperty("viewer_filter")]
	[Preserve]
	public ChallengeViewerFilter ViewerFilter; //Field offset: 0x50
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ChallengeVisibility>))]
	[JsonProperty("visibility")]
	[Preserve]
	public ChallengeVisibility Visibility; //Field offset: 0x54

	[Preserve]
	public ChallengeOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetDescription(string value) { }

	[Preserve]
	public void SetEndDate(Nullable<DateTime> value) { }

	[Preserve]
	public void SetIncludeActiveChallenges(bool value) { }

	[Preserve]
	public void SetIncludeFutureChallenges(bool value) { }

	[Preserve]
	public void SetIncludePastChallenges(bool value) { }

	[Preserve]
	public void SetLeaderboardName(string value) { }

	[Preserve]
	public void SetStartDate(Nullable<DateTime> value) { }

	[Preserve]
	public void SetTitle(string value) { }

	[Preserve]
	public void SetViewerFilter(ChallengeViewerFilter value) { }

	[Preserve]
	public void SetVisibility(ChallengeVisibility value) { }

	public string ToJson() { }

}

