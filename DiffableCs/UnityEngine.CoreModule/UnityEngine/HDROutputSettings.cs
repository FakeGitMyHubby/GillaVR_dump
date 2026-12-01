namespace UnityEngine;

public class HDROutputSettings
{
	public static HDROutputSettings[] displays; //Field offset: 0x0
	private static HDROutputSettings _mainDisplay; //Field offset: 0x8
	private int m_DisplayIndex; //Field offset: 0x10

	public bool active
	{
		 get { } //Length: 120
	}

	public bool automaticHDRTonemapping
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public bool available
	{
		 get { } //Length: 120
	}

	public ColorGamut displayColorGamut
	{
		 get { } //Length: 120
	}

	public GraphicsFormat graphicsFormat
	{
		 get { } //Length: 120
	}

	public bool HDRModeChangeRequested
	{
		 get { } //Length: 120
	}

	public static HDROutputSettings main
	{
		 get { } //Length: 88
	}

	public int maxFullFrameToneMapLuminance
	{
		 get { } //Length: 120
	}

	public int maxToneMapLuminance
	{
		 get { } //Length: 120
	}

	public int minToneMapLuminance
	{
		 get { } //Length: 120
	}

	public float paperWhiteNits
	{
		 get { } //Length: 120
	}

	private static HDROutputSettings() { }

	internal HDROutputSettings() { }

	internal HDROutputSettings(int displayIndex) { }

	public bool get_active() { }

	public bool get_automaticHDRTonemapping() { }

	public bool get_available() { }

	public ColorGamut get_displayColorGamut() { }

	public GraphicsFormat get_graphicsFormat() { }

	public bool get_HDRModeChangeRequested() { }

	public static HDROutputSettings get_main() { }

	public int get_maxFullFrameToneMapLuminance() { }

	public int get_maxToneMapLuminance() { }

	public int get_minToneMapLuminance() { }

	public float get_paperWhiteNits() { }

	private static bool GetActive(int displayIndex) { }

	private static bool GetAutomaticHDRTonemapping(int displayIndex) { }

	private static bool GetAvailable(int displayIndex) { }

	private static ColorGamut GetDisplayColorGamut(int displayIndex) { }

	private static GraphicsFormat GetGraphicsFormat(int displayIndex) { }

	private static bool GetHDRModeChangeRequested(int displayIndex) { }

	private static int GetMaxFullFrameToneMapLuminance(int displayIndex) { }

	private static int GetMaxToneMapLuminance(int displayIndex) { }

	private static int GetMinToneMapLuminance(int displayIndex) { }

	private static float GetPaperWhiteNits(int displayIndex) { }

	public void RequestHDRModeChange(bool enabled) { }

	private static void RequestHDRModeChangeInternal(int displayIndex, bool enabled) { }

	public void set_automaticHDRTonemapping(bool value) { }

	private static void SetAutomaticHDRTonemapping(int displayIndex, bool scripted) { }

}

