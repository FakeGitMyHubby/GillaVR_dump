namespace Photon.Realtime;

public class MatchmakingReconnectInformation
{
	public string Room; //Field offset: 0x10
	public string Region; //Field offset: 0x18
	public string AppVersion; //Field offset: 0x20
	public string UserId; //Field offset: 0x28
	public long TimeoutInTicks; //Field offset: 0x30
	public int DefaultTimeout; //Field offset: 0x38

	public bool HasTimedOut
	{
		 get { } //Length: 140
	}

	public DateTime Timeout
	{
		 get { } //Length: 32
		 set { } //Length: 108
	}

	public MatchmakingReconnectInformation() { }

	public bool get_HasTimedOut() { }

	public DateTime get_Timeout() { }

	public virtual void Set(RealtimeClient client) { }

	public void Set(RealtimeClient client, TimeSpan timeSpan) { }

	public void set_Timeout(DateTime value) { }

	public override string ToString() { }

}

