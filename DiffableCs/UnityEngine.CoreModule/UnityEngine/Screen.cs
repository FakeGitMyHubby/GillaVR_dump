namespace UnityEngine;

public sealed class Screen
{

	public static float dpi
	{
		 get { } //Length: 40
	}

	public static bool fullScreen
	{
		 get { } //Length: 40
	}

	public static int height
	{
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
		 get { } //Length: 40
	}

	public static float get_dpi() { }

	public static bool get_fullScreen() { }

	public static int get_height() { }

	public static int get_msaaSamples() { }

	public static ScreenOrientation get_orientation() { }

	public static int get_width() { }

	private static int GetMSAASamples() { }

	private static ScreenOrientation GetScreenOrientation() { }

	public static void SetMSAASamples(int numSamples) { }

}

