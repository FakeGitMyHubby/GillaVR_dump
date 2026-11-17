namespace Photon.Voice.Unity.UtilityScripts;

[DisallowMultipleComponent]
[RequireComponent(typeof(VoiceConnection))]
public class SaveIncomingStreamToFile : VoiceComponent
{
	private class LoggerImpl : T
	{
		private VoiceLogger voiceLogger; //Field offset: 0x10
		private LogLevel voiceLoggerLastLevel; //Field offset: 0x18
		private Object obj; //Field offset: 0x20
		private string objName; //Field offset: 0x28
		private string tag; //Field offset: 0x30

		public LogLevel Level
		{
			 get { } //Length: 128
		}

		public LoggerImpl() { }

		public LogLevel get_Level() { }

		public void Log(LogLevel level, string fmt, object[] args) { }

		public void SetObjName(string n) { }

		public void SetVoiceLogger(VoiceLogger voiceLogger, Object obj, string tag) { }

	}

	private VoiceConnection voiceConnection; //Field offset: 0x28
	[SerializeField]
	private bool muteLocalSpeaker; //Field offset: 0x30

	public SaveIncomingStreamToFile() { }

	protected override void Awake() { }

	private string GetFilePath(RemoteVoiceLink remoteVoiceLink) { }

	private void OnDestroy() { }

	private void OnRemoteVoiceAdded(RemoteVoiceLink remoteVoiceLink) { }

	private void OnSpeakerLinked(Speaker speaker) { }

}

