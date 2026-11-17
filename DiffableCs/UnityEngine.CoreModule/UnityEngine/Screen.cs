namespace UnityEngine;

[NativeHeader("Runtime/Graphics/WindowLayout.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/ScreenManager.h")]
[StaticAccessor("GetScreenManager()", 0)]
public sealed class Screen
{

	public static float dpi
	{
		[NativeName("GetDPI")]
		 get { } //Length: 40
	}

	public static bool fullScreen
	{
		[NativeName("IsFullscreen")]
		 get { } //Length: 40
	}

	public static int height
	{
		[NativeMethod(Name = "GetHeight", IsThreadSafe = True)]
		 get { } //Length: 40
	}

	public static int msaaSamples
	{
		 get { } //Length: 40
	}

	public static ScreenOrientation orientation
	{
		 get { } //Length: 40
	}

	public static int width
	{
		[NativeMethod(Name = "GetWidth", IsThreadSafe = True)]
		 get { } //Length: 40
	}

	[NativeName("GetDPI")]
	public static float get_dpi() { }

	[NativeName("IsFullscreen")]
	public static bool get_fullScreen() { }

	[NativeMethod(Name = "GetHeight", IsThreadSafe = True)]
	public static int get_height() { }

	public static int get_msaaSamples() { }

	public static ScreenOrientation get_orientation() { }

	[NativeMethod(Name = "GetWidth", IsThreadSafe = True)]
	public static int get_width() { }

	[NativeName("GetRequestedMSAASamples")]
	private static int GetMSAASamples() { }

	private static ScreenOrientation GetScreenOrientation() { }

	[NativeName("SetRequestedMSAASamples")]
	public static void SetMSAASamples(int numSamples) { }

}

