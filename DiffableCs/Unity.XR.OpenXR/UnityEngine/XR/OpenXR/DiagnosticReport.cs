namespace UnityEngine.XR.OpenXR;

internal class DiagnosticReport
{
	private const string LibraryName = null; //Field offset: 0x0
	public static readonly ulong k_NullSection; //Field offset: 0x0

	public DiagnosticReport() { }

	public static void AddEventEntry(string eventName, string eventData) { }

	public static void AddSectionBreak(ulong sectionHandle) { }

	public static void AddSectionEntry(ulong sectionHandle, string sectionEntry, string sectionBody) { }

	public static void DumpReport(string reason) { }

	internal static string GenerateReport() { }

	public static ulong GetSection(string sectionName) { }

	private static void Internal_DumpReport() { }

	private static void Internal_DumpReport(string reason) { }

	private static nint Internal_GenerateReport() { }

	private static void Internal_ReleaseReport(nint report) { }

	public static void StartReport() { }

}

