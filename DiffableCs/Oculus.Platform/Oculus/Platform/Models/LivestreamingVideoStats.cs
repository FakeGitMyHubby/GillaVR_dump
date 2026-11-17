namespace Oculus.Platform.Models;

[Preserve]
public class LivestreamingVideoStats
{
	[CompilerGenerated]
	private int <CommentCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <ReactionCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private string <TotalViews>k__BackingField; //Field offset: 0x18

	[JsonProperty("comment_count")]
	[Preserve]
	public int CommentCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("reaction_count")]
	[Preserve]
	public int ReactionCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("total_views")]
	[Preserve]
	public string TotalViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LivestreamingVideoStats() { }

	[CompilerGenerated]
	public int get_CommentCount() { }

	[CompilerGenerated]
	public int get_ReactionCount() { }

	[CompilerGenerated]
	public string get_TotalViews() { }

	[CompilerGenerated]
	public void set_CommentCount(int value) { }

	[CompilerGenerated]
	public void set_ReactionCount(int value) { }

	[CompilerGenerated]
	public void set_TotalViews(string value) { }

	public string ToJson() { }

}

