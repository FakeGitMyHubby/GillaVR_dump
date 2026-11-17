namespace UnityEngine.XR.OpenXR;

public class ApiLayers
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ApiLayer, bool> <>9__20_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsEnabled>b__20_1(ApiLayer layer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public string layerName; //Field offset: 0x10
		public Architecture libraryArchitecture; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal bool <IsEnabled>b__0(ApiLayer layer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public string layerName; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <IsEnabled>b__0(ApiLayer layer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public string layerName; //Field offset: 0x10
		public Architecture libraryArchitecture; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal bool <SetEnabled>b__0(ApiLayer layer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public string layerName; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal bool <SetEnabled>b__0(ApiLayer layer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public string layerName; //Field offset: 0x10
		public Architecture libraryArchitecture; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal bool <SetIndex>b__0(ApiLayer layer) { }

	}

	internal class AndroidPlatformSupport : IComparable<U>, T
	{
		private const string k_OpenXRPackageName = null; //Field offset: 0x0
		private const string k_AndroidApiLayersPath = null; //Field offset: 0x0
		internal const string k_SoExt = null; //Field offset: 0x0
		private const string k_Arm64Arch = null; //Field offset: 0x0
		private static readonly Architecture[] s_SupportedArchitectures; //Field offset: 0x0
		private static readonly string[] s_SupportedExtensions; //Field offset: 0x8

		private static AndroidPlatformSupport() { }

		public AndroidPlatformSupport() { }

		public string GetApiLayersDir() { }

		public string GetBundleDir() { }

		public string GetExpectedArchitectureImportString(Architecture architecture) { }

		public Architecture[] GetSupportedArchitectures() { }

		public string[] GetSupportedExtensions() { }

		public void Setup(nint hookGetInstanceProcAddr) { }

		public void Teardown(ulong xrInstance) { }

	}

	internal class ApiDumpLogSupport : LogSupport
	{
		internal const string k_LayerName = null; //Field offset: 0x0
		private const string k_LogFileNameConst = null; //Field offset: 0x0
		private const string k_LogPrefixConst = null; //Field offset: 0x0
		private const string k_WindowsFileEnvVar = null; //Field offset: 0x0
		private const string k_WindowsExportTypeEnvVar = null; //Field offset: 0x0

		protected override string LogFileName
		{
			 get { } //Length: 64
		}

		protected override string LogPrefix
		{
			 get { } //Length: 64
		}

		public ApiDumpLogSupport() { }

		[RuntimeInitializeOnLoadMethod(4)]
		public static void AddSupport() { }

		protected override string get_LogFileName() { }

		protected override string get_LogPrefix() { }

		protected override void SetupLog() { }

		private void SetupWindowsLog() { }

		public override void Teardown(ulong xrInstance) { }

		private void TeardownWindowsLog() { }

	}

	public struct ApiLayer
	{
		[SerializeField]
		private ApiLayerJson m_Json; //Field offset: 0x0
		[SerializeField]
		private string m_JsonFileName; //Field offset: 0x28
		[SerializeField]
		private Architecture m_LibraryArchitecture; //Field offset: 0x30
		[SerializeField]
		private bool m_IsEnabled; //Field offset: 0x34

		public string apiVersion
		{
			 get { } //Length: 8
		}

		public string description
		{
			 get { } //Length: 8
		}

		public string implementationVersion
		{
			 get { } //Length: 8
		}

		public bool isEnabled
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		internal string jsonFileName
		{
			 get { } //Length: 8
		}

		public Architecture libraryArchitecture
		{
			 get { } //Length: 8
		}

		public string libraryPath
		{
			 get { } //Length: 8
		}

		public string name
		{
			 get { } //Length: 8
		}

		internal ApiLayer(ApiLayerJson json, string jsonFileName, Architecture libraryArchitecture, bool isEnabled) { }

		public string get_apiVersion() { }

		public string get_description() { }

		public string get_implementationVersion() { }

		public bool get_isEnabled() { }

		internal string get_jsonFileName() { }

		public Architecture get_libraryArchitecture() { }

		public string get_libraryPath() { }

		public string get_name() { }

		internal void set_isEnabled(bool value) { }

	}

	internal struct ApiLayerJson
	{
		public string name; //Field offset: 0x0
		public string library_path; //Field offset: 0x8
		public string api_version; //Field offset: 0x10
		public string implementation_version; //Field offset: 0x18
		public string description; //Field offset: 0x20

	}

	internal struct ApiLayerManifestJson
	{
		public string file_format_version; //Field offset: 0x0
		public ApiLayerJson api_layer; //Field offset: 0x8

	}

	internal class CoreValidationLogSupport : LogSupport
	{
		internal const string k_LayerName = null; //Field offset: 0x0
		private const string k_LogFileNameConst = null; //Field offset: 0x0
		private const string k_LogPrefixConst = null; //Field offset: 0x0
		private const string k_WindowsFileEnvVar = null; //Field offset: 0x0
		private const string k_WindowsExportTypeEnvVar = null; //Field offset: 0x0

		protected override string LogFileName
		{
			 get { } //Length: 64
		}

		protected override string LogPrefix
		{
			 get { } //Length: 64
		}

		public CoreValidationLogSupport() { }

		[RuntimeInitializeOnLoadMethod(4)]
		public static void AddSupport() { }

		protected override string get_LogFileName() { }

		protected override string get_LogPrefix() { }

		protected override void SetupLog() { }

		private void SetupWindowsLog() { }

		public override void Teardown(ulong xrInstance) { }

		private void TeardownWindowsLog() { }

	}

	private static class FileProcessor
	{

		internal static void CleanupApiLayerFiles(string layerName, string jsonPath) { }

		internal static bool CopyApiLayerFiles(string jsonPath, string libraryPath, Architecture libraryArchitecture, IPlatformSupport platformSupport, ref ApiLayerManifestJson layerManifest) { }

		internal static string ResolveLibraryPath(string jsonPath, string libraryPath) { }

	}

	internal interface IPlatformSupport : IComparable<FixedList128Bytes<T>>
	{

		public string GetApiLayersDir() { }

		public string GetBundleDir() { }

		public Architecture[] GetSupportedArchitectures() { }

		public string[] GetSupportedExtensions() { }

	}

	public interface ISupport
	{

		public void Setup(nint hookGetInstanceProcAddr) { }

		public void Teardown(ulong xrInstance) { }

	}

	internal abstract class LogSupport : T
	{
		private const char k_NewLineChar = null; //Field offset: 0x0
		protected const string k_TextExportType = null; //Field offset: 0x0
		protected const string k_LogsDir = null; //Field offset: 0x0
		protected string m_LogFilePath; //Field offset: 0x10

		protected abstract string LogFileName
		{
			 get { } //Length: 0
		}

		protected abstract string LogPrefix
		{
			 get { } //Length: 0
		}

		protected LogSupport() { }

		protected abstract string get_LogFileName() { }

		protected abstract string get_LogPrefix() { }

		protected string GetDefaultLogPath() { }

		protected void ProcessLog() { }

		private void ProcessLogFile(string filePath, int maxLines = null) { }

		public virtual void Setup(nint hookGetInstanceProcAddr) { }

		protected abstract void SetupLog() { }

		public virtual void Teardown(ulong xrInstance) { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	internal class WindowsPlatformSupport : T, IComparable<FixedList128Bytes<T>>
	{
		private const string k_WindowsApiLayersPath = null; //Field offset: 0x0
		private const string k_ApiLayerPathVar = null; //Field offset: 0x0
		private const string k_PathSeparator = null; //Field offset: 0x0
		private const string k_DllExt = null; //Field offset: 0x0
		private const string k_OpenXRPackageName = null; //Field offset: 0x0
		private static readonly Architecture[] s_SupportedArchitectures; //Field offset: 0x0
		private string m_OriginalEnabledLayersPath; //Field offset: 0x10

		public int callbackOrder
		{
			 get { } //Length: 8
		}

		private static WindowsPlatformSupport() { }

		public WindowsPlatformSupport() { }

		public int get_callbackOrder() { }

		public string GetApiLayersDir() { }

		public string GetBundleDir() { }

		public Architecture[] GetSupportedArchitectures() { }

		public string[] GetSupportedExtensions() { }

		public void Setup(nint hookGetInstanceProcAddr) { }

		public void Teardown(ulong xrInstance) { }

	}

	internal const string k_OpenXRApiMajorVersionFallback = null; //Field offset: 0x0
	internal const string k_JsonExt = null; //Field offset: 0x0
	internal const string k_LibraryPathPrefix = null; //Field offset: 0x0
	internal const string k_EditorXrDir = null; //Field offset: 0x0
	internal const string k_EditorApiLayersDir = null; //Field offset: 0x0
	internal const string k_LogPrefix = null; //Field offset: 0x0
	internal const string k_FileFormatVersion = null; //Field offset: 0x0
	internal const string k_RuntimeOpenXRPath = null; //Field offset: 0x0
	internal const string k_RuntimeApiLayersPath = null; //Field offset: 0x0
	internal const string k_RuntimeExplicitLayersDir = null; //Field offset: 0x0
	internal static readonly char[] k_PathTrimChars; //Field offset: 0x0
	[SerializeField]
	private List<ApiLayer> m_Collection; //Field offset: 0x10

	public IReadOnlyList<ApiLayer> collection
	{
		 get { } //Length: 8
	}

	private static ApiLayers() { }

	internal ApiLayers() { }

	private bool Exists(string layerName, Architecture libraryArchitecture) { }

	public IReadOnlyList<ApiLayer> get_collection() { }

	internal static string GetExplicitLayersDir() { }

	public bool IsEnabled(string layerName, Architecture libraryArchitecture) { }

	public bool IsEnabled(string layerName) { }

	public void SetEnabled(string layerName, Architecture libraryArchitecture, bool enabled) { }

	public void SetEnabled(ApiLayer apiLayer, bool enabled) { }

	public void SetEnabled(string layerName, bool enabled) { }

	public bool SetIndex(int originalIndex, int destinationIndex) { }

	public bool SetIndex(string layerName, Architecture libraryArchitecture, int destinationIndex) { }

	public bool SetIndex(ApiLayer apiLayer, int destinationIndex) { }

}

