namespace Oculus.Platform.Models;

public class LivestreamingStatus
{
	private bool <CommentsVisible>k__BackingField; //Field offset: 0x10
	private bool <IsPaused>k__BackingField; //Field offset: 0x11
	private bool <LivestreamingEnabled>k__BackingField; //Field offset: 0x12
	private int <LivestreamingType>k__BackingField; //Field offset: 0x14
	private bool <MicEnabled>k__BackingField; //Field offset: 0x18

	public bool CommentsVisible
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsPaused
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool LivestreamingEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int LivestreamingType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool MicEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LivestreamingStatus() { }

	public bool get_CommentsVisible() { }

	public bool get_IsPaused() { }

	public bool get_LivestreamingEnabled() { }

	public int get_LivestreamingType() { }

	public bool get_MicEnabled() { }

	public void set_CommentsVisible(bool value) { }

	public void set_IsPaused(bool value) { }

	public void set_LivestreamingEnabled(bool value) { }

	public void set_LivestreamingType(int value) { }

	public void set_MicEnabled(bool value) { }

	public string ToJson() { }

}

