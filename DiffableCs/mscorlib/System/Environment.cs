namespace System;

public static class Environment
{
	private struct ListBuilder`1
	{
		private TEnum[] _items; //Field offset: 0x0
		private TEnum _item; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private int _capacity; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 8
		}

		public TEnum Item
		{
			 get { } //Length: 52
		}

		public ListBuilder`1(int capacity) { }

		public void Add(TEnum item) { }

		public void CopyTo(object[] array, int index) { }

		public int get_Count() { }

		public TEnum get_Item(int index) { }

		public TEnum[] ToArray() { }

	}

	public enum SpecialFolder : int
	{
		MyDocuments = null,
		Desktop = null,
		MyComputer = null,
		Programs = null,
		Personal = null,
		Favorites = null,
		Startup = null,
		Recent = null,
		SendTo = null,
		StartMenu = null,
		MyMusic = null,
		DesktopDirectory = null,
		Templates = null,
		ApplicationData = null,
		LocalApplicationData = null,
		InternetCache = null,
		Cookies = null,
		History = null,
		CommonApplicationData = null,
		System = null,
		ProgramFiles = null,
		MyPictures = null,
		CommonProgramFiles = null,
		MyVideos = null,
		NetworkShortcuts = null,
		Fonts = null,
		CommonStartMenu = null,
		CommonPrograms = null,
		CommonStartup = null,
		CommonDesktopDirectory = null,
		PrinterShortcuts = null,
		Windows = null,
		UserProfile = null,
		SystemX86 = null,
		ProgramFilesX86 = null,
		CommonProgramFilesX86 = null,
		CommonTemplates = null,
		CommonDocuments = null,
		CommonAdminTools = null,
		AdminTools = null,
		CommonMusic = null,
		CommonPictures = null,
		CommonVideos = null,
		Resources = null,
		LocalizedResources = null,
		CommonOemLinks = null,
		CDBurning = null,
	}

	private const string mono_corlib_version = null; //Field offset: 0x0
	private static string nl; //Field offset: 0x0
	private static OperatingSystem os; //Field offset: 0x8

	public static string CurrentDirectory
	{
		 get { } //Length: 8
	}

	public static int CurrentManagedThreadId
	{
		 get { } //Length: 32
	}

	public static bool HasShutdownStarted
	{
		 get { } //Length: 4
	}

	public static bool Is64BitOperatingSystem
	{
		 get { } //Length: 4
	}

	public static bool Is64BitProcess
	{
		 get { } //Length: 8
	}

	internal static bool IsRunningOnWindows
	{
		 get { } //Length: 24
	}

	internal static bool IsUnix
	{
		 get { } //Length: 40
	}

	public static string MachineName
	{
		 get { } //Length: 4
	}

	public static string NewLine
	{
		 get { } //Length: 120
	}

	public static OperatingSystem OSVersion
	{
		 get { } //Length: 196
	}

	internal static PlatformID Platform
	{
		 get { } //Length: 4
	}

	public static int ProcessorCount
	{
		 get { } //Length: 4
	}

	public static string StackTrace
	{
		 get { } //Length: 108
	}

	public static int SystemPageSize
	{
		 get { } //Length: 4
	}

	public static int TickCount
	{
		 get { } //Length: 4
	}

	public static string UserDomainName
	{
		 get { } //Length: 4
	}

	public static string UserName
	{
		 get { } //Length: 4
	}

	internal static Version CreateVersionFromString(string info) { }

	public static void Exit(int exitCode) { }

	public static void FailFast(string message) { }

	internal static void FailFast(string message, Exception exception, string errorSource) { }

	public static void FailFast(string message, Exception exception) { }

	public static string get_CurrentDirectory() { }

	public static int get_CurrentManagedThreadId() { }

	public static bool get_HasShutdownStarted() { }

	public static bool get_Is64BitOperatingSystem() { }

	public static bool get_Is64BitProcess() { }

	internal static bool get_IsRunningOnWindows() { }

	internal static bool get_IsUnix() { }

	public static string get_MachineName() { }

	public static string get_NewLine() { }

	public static OperatingSystem get_OSVersion() { }

	internal static PlatformID get_Platform() { }

	public static int get_ProcessorCount() { }

	public static string get_StackTrace() { }

	public static int get_SystemPageSize() { }

	public static int get_TickCount() { }

	public static string get_UserDomainName() { }

	public static string get_UserName() { }

	public static string[] GetCommandLineArgs() { }

	public static string GetEnvironmentVariable(string variable) { }

	public static string GetFolderPath(SpecialFolder folder) { }

	public static string GetFolderPath(SpecialFolder folder, SpecialFolderOption option) { }

	private static bool GetIs64BitOperatingSystem() { }

	internal static string GetMachineConfigPath() { }

	private static string GetNewLine() { }

	internal static string GetOSVersionString() { }

	internal static int GetPageSize() { }

	internal static string GetResourceString(string key) { }

	internal static string GetResourceString(string key, object[] values) { }

	internal static string GetResourceStringEncodingName(int codePage) { }

	internal static string GetStackTrace(Exception e, bool needFileInfo) { }

	private static string GetWindowsFolderPath(int folder) { }

	internal static string internalGetEnvironmentVariable(string variable) { }

	internal static string internalGetEnvironmentVariable_native(nint variable) { }

	internal static string internalGetHome() { }

	internal static void InternalSetEnvironmentVariable(char* variable, int variable_length, char* value, int value_length) { }

	internal static void InternalSetEnvironmentVariable(string variable, string value) { }

	private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback) { }

	public static void SetEnvironmentVariable(string variable, string value) { }

	internal static string UnixGetFolderPath(SpecialFolder folder, SpecialFolderOption option) { }

}

