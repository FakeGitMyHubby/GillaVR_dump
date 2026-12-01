namespace Oculus.Platform.Models;

public class LivestreamingVideoStats
{
	private int <CommentCount>k__BackingField; //Field offset: 0x10
	private int <ReactionCount>k__BackingField; //Field offset: 0x14
	private string <TotalViews>k__BackingField; //Field offset: 0x18

	public int CommentCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int ReactionCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string TotalViews
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LivestreamingVideoStats() { }

	public int get_CommentCount() { }

	public int get_ReactionCount() { }

	public string get_TotalViews() { }

	public void set_CommentCount(int value) { }

	public void set_ReactionCount(int value) { }

	public void set_TotalViews(string value) { }

	public string ToJson() { }

}

