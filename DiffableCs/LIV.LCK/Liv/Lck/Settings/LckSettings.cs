namespace Liv.Lck.Settings;

public class LckSettings : ScriptableObject
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__10_0(PassData data, UnsafeGraphContext context) { }

	}

	public enum LimiterType : int
	{
		SoftClip = null,
		None = null,
		GillaPeak = null,
	}

	public enum MicPermissionAskType : int
	{
		OnAppStartup = null,
		OnTabletSpawn = null,
		OnMicUnmute = null,
		NeverAskFromLck = null,
	}

	public const string SettingsPath = null; //Field offset: 0x0
	public const string Version = null; //Field offset: 0x0
	public const int Build = null; //Field offset: 0x0
	private static LckSettings _instance; //Field offset: 0x0
	public const int RequiredAndroidApiLevel = null; //Field offset: 0x0
	public bool ShowSetupWizard; //Field offset: 0x18
	public string DismissedUpdateVersion; //Field offset: 0x20
	public string LastShownOverviewVersion; //Field offset: 0x28
	public string DismissedNotificationBarVersion; //Field offset: 0x30
	public string TrackingId; //Field offset: 0x38
	public string GameName; //Field offset: 0x40
	public string RecordingFilenamePrefix; //Field offset: 0x48
	public string RecordingAlbumName; //Field offset: 0x50
	public string RecordingDateSuffixFormat; //Field offset: 0x58
	public MicPermissionAskType MicPermissionType; //Field offset: 0x60
	public bool AddMicPermissionsToAndroidManifest; //Field offset: 0x64
	public bool AddControlCenterPermissionsToAndroidManifest; //Field offset: 0x65
	public bool AddInternetPermissionsToAndroidManifest; //Field offset: 0x66
	public bool DisableIntervaledRendering; //Field offset: 0x67
	public LogLevel BaseLogLevel; //Field offset: 0x68
	public LogLevel MicrophoneLogLevel; //Field offset: 0x6C
	public LogLevel NativeLogLevel; //Field offset: 0x70
	public LevelFilter CoreLogLevel; //Field offset: 0x74
	public bool ShowOpenGLMessages; //Field offset: 0x78
	public float GameAudioSyncTimeOffsetInMS; //Field offset: 0x7C
	public LimiterType AudioLimiter; //Field offset: 0x80
	public int FallbackSampleRate; //Field offset: 0x84
	public ImageFileFormat ImageCaptureFileFormat; //Field offset: 0x88
	public string TriggerEnterTag; //Field offset: 0x90

	public static LckSettings Instance
	{
		 get { } //Length: 544
	}

	public LckSettings() { }

	public static LckSettings get_Instance() { }

	private void OnValidate() { }

}

