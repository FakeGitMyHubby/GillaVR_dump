namespace Photon.Voice.Unity.UtilityScripts;

public class MicrophonePermission : VoiceComponent
{
	private static Action<bool> MicrophonePermissionCallback; //Field offset: 0x0
	private bool isRequesting; //Field offset: 0x28
	private bool hasPermission; //Field offset: 0x29
	private bool autoStart; //Field offset: 0x2A

	public static event Action<bool> MicrophonePermissionCallback
	{
		 add { } //Length: 204
		 remove { } //Length: 204
	}

	public bool HasPermission
	{
		 get { } //Length: 8
		private set { } //Length: 896
	}

	public MicrophonePermission() { }

	public static void add_MicrophonePermissionCallback(Action<bool> value) { }

	protected override void Awake() { }

	public bool get_HasPermission() { }

	public void InitVoice() { }

	internal void PermissionCallbacks_PermissionDenied(string permissionName) { }

	internal void PermissionCallbacks_PermissionDeniedAndDontAskAgain(string permissionName) { }

	internal void PermissionCallbacks_PermissionGranted(string permissionName) { }

	public static void remove_MicrophonePermissionCallback(Action<bool> value) { }

	private void set_HasPermission(bool value) { }

}

