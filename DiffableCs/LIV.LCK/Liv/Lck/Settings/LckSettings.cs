namespace Liv.Lck.Settings;

public class LckSettings : ScriptableObject
{
	[CompilerGenerated]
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
	}

	public enum MicPermissionAskType : int
	{
		OnAppStartup = null,
		OnTabletSpawn = null,
		OnMicUnmute = null,
		NeverAskFromLck = null,
	}

	public const string SettingsPath = null; //Field offset: 0x0
	[HideInInspector]
	public const string Version = null; //Field offset: 0x0
	[HideInInspector]
	public const int Build = null; //Field offset: 0x0
	private static LckSettings _instance; //Field offset: 0x0
	public const int RequiredAndroidApiLevel = null; //Field offset: 0x0
	[SerializeField]
	public bool ShowSetupWizard; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	public string DismissedUpdateVersion; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public string LastShownOverviewVersion; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	public string DismissedNotificationBarVersion; //Field offset: 0x30
	[SerializeField]
	public string TrackingId; //Field offset: 0x38
	[SerializeField]
	public string GameName; //Field offset: 0x40
	[SerializeField]
	[Space(10)]
	public string RecordingFilenamePrefix; //Field offset: 0x48
	[SerializeField]
	public string RecordingAlbumName; //Field offset: 0x50
	[SerializeField]
	public string RecordingDateSuffixFormat; //Field offset: 0x58
	[Header("Advanced")]
	[SerializeField]
	[Space(10)]
	[Tooltip("When should the user be asked for microphone access permission in Android builds.")]
	public MicPermissionAskType MicPermissionType; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Allow LCK to modify the AndroidManifest.xml file to add Microphone permissions. Disable if you want to manually add permissions.")]
	public bool AddMicPermissionsToAndroidManifest; //Field offset: 0x64
	[SerializeField]
	[Tooltip("Allow LCK to modify the AndroidManifest.xml file to allow the LIV Control Center app (for streaming) to be launched and queried. Disable if you want to remove the permission.")]
	public bool AddControlCenterPermissionsToAndroidManifest; //Field offset: 0x65
	[SerializeField]
	[Tooltip("Allow LCK to modify the AndroidManifest.xml file to add Internet permissions. Disable if you want to manually add permissions.")]
	public bool AddInternetPermissionsToAndroidManifest; //Field offset: 0x66
	[SerializeField]
	[Tooltip("Intervaled rendering can cause flickering artifacts for some VRIK users. Disable intervaled rendering if you notice flickering in the LCK viewfinder.")]
	public bool DisableIntervaledRendering; //Field offset: 0x67
	[Header("Logging")]
	[SerializeField]
	[Space(10)]
	public LogLevel BaseLogLevel; //Field offset: 0x68
	[SerializeField]
	public LogLevel MicrophoneLogLevel; //Field offset: 0x6C
	[SerializeField]
	public LogLevel NativeLogLevel; //Field offset: 0x70
	[SerializeField]
	public LevelFilter CoreLogLevel; //Field offset: 0x74
	[SerializeField]
	[Tooltip("OpenGL messages can be useful to debug errors happening at graphics API level.")]
	public bool ShowOpenGLMessages; //Field offset: 0x78
	[Header("Audio")]
	[SerializeField]
	[Tooltip("Game audio may appear ahead or behind the game visuals in your game recordings. This property allows for Game Audio to be shifted forward or backwards by the provided milliseconds. Positive values will move the audio forward in time, negative backwards.")]
	public float GameAudioSyncTimeOffsetInMS; //Field offset: 0x7C
	[SerializeField]
	[Tooltip("Enabling the audio limiter results in limiter compression applied to the recordings audio.")]
	public LimiterType AudioLimiter; //Field offset: 0x80
	[SerializeField]
	[Tooltip("The sample rate used by LCK if it can't get the samplerate from other sources")]
	public int FallbackSampleRate; //Field offset: 0x84
	[Header("Photo")]
	[SerializeField]
	[Tooltip("The format Photo images will be saved in.")]
	public ImageFileFormat ImageCaptureFileFormat; //Field offset: 0x88
	[Header("Tablet Using Collider Settings")]
	[SerializeField]
	[Space(10)]
	[Tooltip("When using the 'LCK Tablet Using Collider' prefab. Trigger events will check this tag. Make sure to add this tag on your XR Rig Direct Interactors for both controllers")]
	public string TriggerEnterTag; //Field offset: 0x90

	public static LckSettings Instance
	{
		 get { } //Length: 544
	}

	public LckSettings() { }

	public static LckSettings get_Instance() { }

	private void OnValidate() { }

}

