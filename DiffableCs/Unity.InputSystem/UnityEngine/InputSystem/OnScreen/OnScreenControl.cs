namespace UnityEngine.InputSystem.OnScreen;

public abstract class OnScreenControl : MonoBehaviour
{
	public enum CursorMode : int
	{
		SoftwareCursor = null,
		HardwareCursorIfAvailable = null,
	}

	private static int s_nbActiveInstances; //Field offset: 0x0
	private static InlinedArray<OnScreenDeviceInfo> s_OnScreenDevices; //Field offset: 0x8
	private InputControl m_Control; //Field offset: 0x20
	private OnScreenControl m_NextControlOnDevice; //Field offset: 0x28
	private InputEventPtr m_InputEventPtr; //Field offset: 0x30

	public InputControl control
	{
		 get { } //Length: 8
	}

	public string controlPath
	{
		 get { } //Length: 12
		 set { } //Length: 56
	}

	protected abstract string controlPathInternal
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal static bool HasAnyActive
	{
		 get { } //Length: 80
	}

	protected OnScreenControl() { }

	public InputControl get_control() { }

	public string get_controlPath() { }

	protected abstract string get_controlPathInternal() { }

	internal static bool get_HasAnyActive() { }

	internal string GetWarningMessage() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected void SendValueToControl(TValue value) { }

	protected void SentDefaultValueToControl() { }

	public void set_controlPath(string value) { }

	protected abstract void set_controlPathInternal(string value) { }

	private void SetupInputControl() { }

}

