//Type is in global namespace

public static class GillaAntiCheat
{
	public static bool ReportsEnabled; //Field offset: 0x0
	public static bool KickOnDetect; //Field offset: 0x1
	public static int Strikes; //Field offset: 0x4

	public static bool Enabled
	{
		 get { } //Length: 124
		 set { } //Length: 120
	}

	private static GillaAntiCheat() { }

	public static void ClearFlags() { }

	public static void Disable() { }

	public static bool get_Enabled() { }

	public static bool IsTampered() { }

	public static void set_Enabled(bool value) { }

	public static void SkipChecks(bool skip) { }

	public static void TrustLibrary(string name) { }

}

