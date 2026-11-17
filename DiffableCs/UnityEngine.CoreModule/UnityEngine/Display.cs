namespace UnityEngine;

[NativeHeader("Runtime/Graphics/DisplayManager.h")]
[UsedByNativeCode]
public class Display
{
	private struct OrderBlock
	{
		internal int order; //Field offset: 0x0
		internal UnityAction callback; //Field offset: 0x8

	}

	public static Display[] displays; //Field offset: 0x0
	private static Display _mainDisplay; //Field offset: 0x8
	private static int m_ActiveEditorGameViewTarget; //Field offset: 0x10
	[CompilerGenerated]
	private static DisplaysUpdatedDelegate onDisplaysUpdated; //Field offset: 0x18
	internal nint nativeDisplay; //Field offset: 0x10

	public static Display main
	{
		 get { } //Length: 88
	}

	public int renderingHeight
	{
		 get { } //Length: 148
	}

	public int renderingWidth
	{
		 get { } //Length: 148
	}

	public bool requiresSrgbBlitToBackbuffer
	{
		 get { } //Length: 120
	}

	public int systemHeight
	{
		 get { } //Length: 148
	}

	public int systemWidth
	{
		 get { } //Length: 148
	}

	private static Display() { }

	internal Display() { }

	internal Display(nint nativeDisplay) { }

	[RequiredByNativeCode]
	internal static void FireDisplaysUpdated() { }

	public static Display get_main() { }

	public int get_renderingHeight() { }

	public int get_renderingWidth() { }

	public bool get_requiresSrgbBlitToBackbuffer() { }

	public int get_systemHeight() { }

	public int get_systemWidth() { }

	[FreeFunction("UnityDisplayManager_DisplayRenderingResolution")]
	private static void GetRenderingExtImpl(nint nativeDisplay, out int w, out int h) { }

	[FreeFunction("UnityDisplayManager_DisplaySystemResolution")]
	private static void GetSystemExtImpl(nint nativeDisplay, out int w, out int h) { }

	[RequiredByNativeCode]
	internal static void RecreateDisplayList(nint[] nativeDisplay) { }

	public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates) { }

	[FreeFunction("UnityDisplayManager_RelativeMouseAt")]
	private static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry) { }

	[FreeFunction("UnityDisplayManager_RequiresSRGBBlitToBackbuffer")]
	private static bool RequiresSrgbBlitToBackbufferImpl(nint nativeDisplay) { }

}

