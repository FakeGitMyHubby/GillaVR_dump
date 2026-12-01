namespace Photon.Voice.Fusion;

public class VoiceNetworkObject : NetworkBehaviour
{
	private VoiceComponentImpl voiceComponentImpl; //Field offset: 0x68
	private VoiceConnection voiceConnection; //Field offset: 0x70
	private Recorder <RecorderInUse>k__BackingField; //Field offset: 0x78
	private Speaker <SpeakerInUse>k__BackingField; //Field offset: 0x80

	public bool IsLocal
	{
		 get { } //Length: 76
	}

	public bool IsRecording
	{
		 get { } //Length: 136
	}

	public bool IsSpeaking
	{
		 get { } //Length: 136
	}

	protected ILogger Logger
	{
		 get { } //Length: 24
	}

	public Recorder RecorderInUse
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Speaker SpeakerInUse
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public VoiceLogger VoiceLogger
	{
		 get { } //Length: 24
	}

	public VoiceNetworkObject() { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public bool get_IsLocal() { }

	public bool get_IsRecording() { }

	public bool get_IsSpeaking() { }

	protected ILogger get_Logger() { }

	public Recorder get_RecorderInUse() { }

	public Speaker get_SpeakerInUse() { }

	public VoiceLogger get_VoiceLogger() { }

	private object GetUserData() { }

	private void set_RecorderInUse(Recorder value) { }

	private void set_SpeakerInUse(Speaker value) { }

	private void SetupRecorder() { }

	private void SetupSpeaker() { }

	public override void Spawned() { }

}

