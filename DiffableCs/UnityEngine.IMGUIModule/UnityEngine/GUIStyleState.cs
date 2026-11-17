namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
public sealed class GUIStyleState
{
	internal delegate SkinChangedDelegate
	{

		public SkinChangedDelegate(object object, nint method) { }

		public virtual void Invoke() { }

	}

	internal nint m_Ptr; //Field offset: 0x10
	private readonly GUIStyle m_SourceStyle; //Field offset: 0x18

	[NativeProperty("Background", False, 0)]
	public Texture2D background
	{
		 get { } //Length: 136
		 set { } //Length: 168
	}

	[NativeProperty("textColor", False, 1)]
	public Color textColor
	{
		 set { } //Length: 104
	}

	public GUIStyleState() { }

	private GUIStyleState(GUIStyle sourceStyle, nint source) { }

	[FreeFunction(Name = "GUIStyleState_Bindings::Cleanup", IsThreadSafe = True, HasExplicitThis = True)]
	private void Cleanup() { }

	private static void Cleanup_Injected(nint _unity_self) { }

	protected override void Finalize() { }

	public Texture2D get_background() { }

	private static nint get_background_Injected(nint _unity_self) { }

	internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, nint source) { }

	[FreeFunction(Name = "GUIStyleState_Bindings::Init", IsThreadSafe = True)]
	private static nint Init() { }

	public void set_background(Texture2D value) { }

	private static void set_background_Injected(nint _unity_self, nint value) { }

	public void set_textColor(Color value) { }

	private static void set_textColor_Injected(nint _unity_self, in Color value) { }

}

