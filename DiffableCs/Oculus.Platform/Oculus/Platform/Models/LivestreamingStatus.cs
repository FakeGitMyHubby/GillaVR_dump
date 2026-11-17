namespace Oculus.Platform.Models;

[Preserve]
public class LivestreamingStatus
{
	[CompilerGenerated]
	private bool <CommentsVisible>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsPaused>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private bool <LivestreamingEnabled>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private int <LivestreamingType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <MicEnabled>k__BackingField; //Field offset: 0x18

	[JsonProperty("comments_visible")]
	[Preserve]
	public bool CommentsVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_paused")]
	[Preserve]
	public bool IsPaused
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("livestreaming_enabled")]
	[Preserve]
	public bool LivestreamingEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("livestreaming_type")]
	[Preserve]
	public int LivestreamingType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("mic_enabled")]
	[Preserve]
	public bool MicEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LivestreamingStatus() { }

	[CompilerGenerated]
	public bool get_CommentsVisible() { }

	[CompilerGenerated]
	public bool get_IsPaused() { }

	[CompilerGenerated]
	public bool get_LivestreamingEnabled() { }

	[CompilerGenerated]
	public int get_LivestreamingType() { }

	[CompilerGenerated]
	public bool get_MicEnabled() { }

	[CompilerGenerated]
	public void set_CommentsVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsPaused(bool value) { }

	[CompilerGenerated]
	public void set_LivestreamingEnabled(bool value) { }

	[CompilerGenerated]
	public void set_LivestreamingType(int value) { }

	[CompilerGenerated]
	public void set_MicEnabled(bool value) { }

	public string ToJson() { }

}

