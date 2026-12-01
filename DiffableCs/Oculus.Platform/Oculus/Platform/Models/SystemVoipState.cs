namespace Oculus.Platform.Models;

public class SystemVoipState
{
	private VoipMuteState <MicrophoneMuted>k__BackingField; //Field offset: 0x10
	private bool <Passthrough>k__BackingField; //Field offset: 0x14
	private int <SharedMemoryHandle>k__BackingField; //Field offset: 0x18
	private SystemVoipStatus <Status>k__BackingField; //Field offset: 0x1C

	public VoipMuteState MicrophoneMuted
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Passthrough
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int SharedMemoryHandle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SystemVoipStatus Status
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SystemVoipState() { }

	public VoipMuteState get_MicrophoneMuted() { }

	public bool get_Passthrough() { }

	public int get_SharedMemoryHandle() { }

	public SystemVoipStatus get_Status() { }

	public void set_MicrophoneMuted(VoipMuteState value) { }

	public void set_Passthrough(bool value) { }

	public void set_SharedMemoryHandle(int value) { }

	public void set_Status(SystemVoipStatus value) { }

	public string ToJson() { }

}

