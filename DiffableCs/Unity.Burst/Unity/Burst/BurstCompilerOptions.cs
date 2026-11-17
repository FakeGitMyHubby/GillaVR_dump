namespace Unity.Burst;

public sealed class BurstCompilerOptions
{
	private const string DisableCompilationArg = null; //Field offset: 0x0
	internal const string OptionSaveExtraContext = null; //Field offset: 0x0
	internal const string OptionDiscardAssemblies = null; //Field offset: 0x0
	internal const string OptionTargetFramework = null; //Field offset: 0x0
	internal const string OptionCompilationId = null; //Field offset: 0x0
	internal const string OptionLibraryOutputMode = null; //Field offset: 0x0
	internal const string OptionSafetyChecks = null; //Field offset: 0x0
	internal const string OptionAotPdbSearchPaths = null; //Field offset: 0x0
	internal const string OptionAlwaysCreateOutput = null; //Field offset: 0x0
	internal const string OptionOutputMode = null; //Field offset: 0x0
	internal const string OptionPrintLogOnMissingPInvokeCallbackAttribute = null; //Field offset: 0x0
	internal const string OptionChunkSize = null; //Field offset: 0x0
	internal const string CompilerCommandShutdown = null; //Field offset: 0x0
	internal const string OptionCompilerThreads = null; //Field offset: 0x0
	internal const string OptionVerbose = null; //Field offset: 0x0
	internal const string OptionAotDecodeFolder = null; //Field offset: 0x0
	internal const string OptionAotKeyFolder = null; //Field offset: 0x0
	internal const string OptionAotEmitLlvmObjects = null; //Field offset: 0x0
	internal const string OptionAotNoNativeToolchain = null; //Field offset: 0x0
	internal const string OptionMethodPrefix = null; //Field offset: 0x0
	internal const string OptionAotOnlyStaticMethods = null; //Field offset: 0x0
	internal const string OptionAotNoLink = null; //Field offset: 0x0
	internal const string OptionAotKeepIntermediateFiles = null; //Field offset: 0x0
	internal const string OptionAotAssembly = null; //Field offset: 0x0
	internal const string OptionAotType = null; //Field offset: 0x0
	internal const string OptionValidateExternalToolChain = null; //Field offset: 0x0
	internal const string OptionAotMethod = null; //Field offset: 0x0
	internal const string CompilerCommandCancel = null; //Field offset: 0x0
	internal const string CompilerCommandDisableCompiler = null; //Field offset: 0x0
	internal static readonly bool ForceDisableBurstCompilation; //Field offset: 0x0
	internal const string CompilerCommandSetProtocolVersionBurst = null; //Field offset: 0x0
	internal const string CompilerCommandRequestSetProtocolVersionEditor = null; //Field offset: 0x0
	internal const string CompilerCommandInitialiseDebuggerCommmand = null; //Field offset: 0x0
	internal const string CompilerCommandRequestInitialiseDebuggerCommmand = null; //Field offset: 0x0
	internal const string CompilerCommandAotCompilation = null; //Field offset: 0x0
	internal const string CompilerCommandDirtyAllAssemblies = null; //Field offset: 0x0
	internal const string CompilerCommandNotifyCompilationFinished = null; //Field offset: 0x0
	internal const string CompilerCommandNotifyCompilationStarted = null; //Field offset: 0x0
	internal const string CompilerCommandNotifyAssemblyCompilationFinished = null; //Field offset: 0x0
	internal const string CompilerCommandNotifyAssemblyCompilationNotRequired = null; //Field offset: 0x0
	internal const string CompilerCommandEnableCompiler = null; //Field offset: 0x0
	internal const string CompilerCommandIsArmTestEnv = null; //Field offset: 0x0
	internal const string CompilerCommandIsNativeApiAvailable = null; //Field offset: 0x0
	internal const string CompilerCommandUnloadBurstNatives = null; //Field offset: 0x0
	internal const string CompilerCommandSetProfileCallbacks = null; //Field offset: 0x0
	internal const string CompilerCommandGetTargetCpuFromHost = null; //Field offset: 0x0
	internal const string CompilerCommandVersionNotification = null; //Field offset: 0x0
	internal const string CompilerCommandDomainReload = null; //Field offset: 0x0
	internal const string CompilerCommandInitialize = null; //Field offset: 0x0
	internal const string CompilerCommandTriggerRecompilation = null; //Field offset: 0x0
	internal const string CompilerCommandIsCurrentCompilationDone = null; //Field offset: 0x0
	internal const string CompilerCommandTriggerSetupRecompilation = null; //Field offset: 0x0
	internal const string CompilerCommandSetDefaultOptions = null; //Field offset: 0x0
	internal const string CompilerCommandILPPCompilation = null; //Field offset: 0x0
	internal const string OptionIncludeRootAssemblyReferences = null; //Field offset: 0x0
	internal const string OptionAotOutputPath = null; //Field offset: 0x0
	internal const string OptionAotAssemblyFolder = null; //Field offset: 0x0
	internal const string OptionFormat = null; //Field offset: 0x0
	internal const string OptionDump = null; //Field offset: 0x0
	internal const string OptionRootAssembly = null; //Field offset: 0x0
	internal const string OptionDisableWarnings = null; //Field offset: 0x0
	internal const string OptionBranchProtection = null; //Field offset: 0x0
	internal const string OptionFloatMode = null; //Field offset: 0x0
	internal const string OptionFloatPrecision = null; //Field offset: 0x0
	internal const string OptionOptForSize = null; //Field offset: 0x0
	internal const string OptionLogTimings = null; //Field offset: 0x0
	internal const string OptionOptLevel = null; //Field offset: 0x0
	internal const string OptionTarget = null; //Field offset: 0x0
	internal const string OptionFastMath = null; //Field offset: 0x0
	internal const string OptionDisableOpt = null; //Field offset: 0x0
	internal const string OptionDisableSafetyChecks = null; //Field offset: 0x0
	internal const string OptionGlobalSafetyChecksSetting = null; //Field offset: 0x0
	internal const string OptionBackend = null; //Field offset: 0x0
	internal const string OptionMinimumOSVersion = null; //Field offset: 0x0
	internal const string OptionPlatform = null; //Field offset: 0x0
	internal const string OptionGroup = null; //Field offset: 0x0
	internal const string OptionBurstcSwitch = null; //Field offset: 0x0
	internal const string BurstInitializeStaticsName = null; //Field offset: 0x0
	internal const string BurstInitializeExternalsName = null; //Field offset: 0x0
	internal const string BurstInitializeName = null; //Field offset: 0x0
	internal const string DefaultLibraryName = null; //Field offset: 0x0
	private const string ForceSynchronousCompilationArg = null; //Field offset: 0x0
	internal const string OptionDebugTrap = null; //Field offset: 0x0
	internal const string OptionDisableVectors = null; //Field offset: 0x0
	internal const string OptionAssemblyDefines = null; //Field offset: 0x0
	internal const string OptionDebugMode = null; //Field offset: 0x0
	internal const string OptionEnableInterpreter = null; //Field offset: 0x0
	internal const string OptionJitManagedDelegateHandle = null; //Field offset: 0x0
	internal const string OptionJitManagedFunctionPointer = null; //Field offset: 0x0
	internal const string OptionJitIsForFunctionPointer = null; //Field offset: 0x0
	internal const string OptionJitCompilationPriority = null; //Field offset: 0x0
	internal const string OptionJitEnableSynchronousCompilation = null; //Field offset: 0x0
	internal const string OptionJitEnableAssemblyCachingLogs = null; //Field offset: 0x0
	internal const string OptionDebug = null; //Field offset: 0x0
	internal const string OptionJitDisableFunctionCaching = null; //Field offset: 0x0
	internal const string OptionCacheDirectory = null; //Field offset: 0x0
	internal const string OptionForceDisableFrameInfoRegistration = null; //Field offset: 0x0
	internal const string OptionStackProtectorBufferSize = null; //Field offset: 0x0
	internal const string OptionJitDisableAssemblyCaching = null; //Field offset: 0x0
	internal const string OptionPlatformConfiguration = null; //Field offset: 0x0
	internal const string OptionStaticLinkage = null; //Field offset: 0x0
	internal const string OptionStackProtector = null; //Field offset: 0x0
	internal const string OptionTempDirectory = null; //Field offset: 0x0
	internal const string OptionEnableDirectExternalLinking = null; //Field offset: 0x0
	internal const string OptionLinkerOptions = null; //Field offset: 0x0
	internal const string OptionJobMarshalling = null; //Field offset: 0x0
	internal const string OptionEnableFrameInfoRegistration = null; //Field offset: 0x0
	internal const string OptionGenerateLinkXml = null; //Field offset: 0x0
	internal const string OptionMetaDataGeneration = null; //Field offset: 0x0
	internal const string OptionDisableStringInterpolationInExceptionMessages = null; //Field offset: 0x0
	internal const string OptionEnableAutoLayoutFallbackCheck = null; //Field offset: 0x0
	private static readonly bool ForceBurstCompilationSynchronously; //Field offset: 0x1
	internal static readonly bool IsSecondaryUnityProcess; //Field offset: 0x2
	private bool _enableBurstCompilation; //Field offset: 0x10
	private bool _enableBurstCompileSynchronously; //Field offset: 0x11
	private bool _enableBurstSafetyChecks; //Field offset: 0x12
	private bool _enableBurstTimings; //Field offset: 0x13
	private bool _enableBurstDebug; //Field offset: 0x14
	private bool _forceEnableBurstSafetyChecks; //Field offset: 0x15
	[CompilerGenerated]
	private readonly bool <IsGlobal>k__BackingField; //Field offset: 0x16
	[CompilerGenerated]
	private Action <OptionsChanged>k__BackingField; //Field offset: 0x18

	[Obsolete("This property is no longer used and will be removed in a future major release")]
	public bool DisableOptimizations
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool EnableBurstCompilation
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	public bool EnableBurstCompileSynchronously
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public bool EnableBurstDebug
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public bool EnableBurstSafetyChecks
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	internal bool EnableBurstTimings
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	[Obsolete("This property is no longer used and will be removed in a future major release. Use the [BurstCompile(FloatMode = FloatMode.Fast)] on the method directly to enable this feature")]
	public bool EnableFastMath
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool ForceEnableBurstSafetyChecks
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public bool IsEnabled
	{
		 get { } //Length: 116
	}

	private bool IsGlobal
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal Action OptionsChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool RequiresSynchronousCompilation
	{
		 get { } //Length: 116
	}

	private static BurstCompilerOptions() { }

	private BurstCompilerOptions() { }

	internal BurstCompilerOptions(bool isGlobal) { }

	private static void AddOption(StringBuilder builder, string option) { }

	private static bool CheckIsSecondaryUnityProcess() { }

	internal BurstCompilerOptions Clone() { }

	internal static ValueTuple<string[], string[], string> DeserialiseCompilationOptionsSafe(string from) { }

	public bool get_DisableOptimizations() { }

	public bool get_EnableBurstCompilation() { }

	public bool get_EnableBurstCompileSynchronously() { }

	public bool get_EnableBurstDebug() { }

	public bool get_EnableBurstSafetyChecks() { }

	internal bool get_EnableBurstTimings() { }

	public bool get_EnableFastMath() { }

	public bool get_ForceEnableBurstSafetyChecks() { }

	public bool get_IsEnabled() { }

	[CompilerGenerated]
	private bool get_IsGlobal() { }

	[CompilerGenerated]
	internal Action get_OptionsChanged() { }

	internal bool get_RequiresSynchronousCompilation() { }

	private static BurstCompileAttribute GetBurstCompileAttribute(MemberInfo memberInfo) { }

	internal static string GetOption(string optionName, object value = null) { }

	internal string GetOptions(BurstCompileAttribute attr = null, bool isForILPostProcessing = null, bool isForCompilerClient = null, bool deterministicCompilation = null) { }

	internal static bool HasBurstCompileAttribute(MemberInfo member) { }

	private void MaybeTriggerRecompilation() { }

	internal static void MergeAttributes(ref BurstCompileAttribute memberAttribute, in BurstCompileAttribute assemblyAttribute) { }

	private void OnOptionsChanged() { }

	internal static string SerialiseCompilationOptionsSafe(string[] roots, string[] folders, string options) { }

	public void set_DisableOptimizations(bool value) { }

	public void set_EnableBurstCompilation(bool value) { }

	public void set_EnableBurstCompileSynchronously(bool value) { }

	public void set_EnableBurstDebug(bool value) { }

	public void set_EnableBurstSafetyChecks(bool value) { }

	internal void set_EnableBurstTimings(bool value) { }

	public void set_EnableFastMath(bool value) { }

	public void set_ForceEnableBurstSafetyChecks(bool value) { }

	[CompilerGenerated]
	internal void set_OptionsChanged(Action value) { }

	private static bool TryGetAttribute(Assembly assembly, out BurstCompileAttribute attribute) { }

	private static bool TryGetAttribute(MemberInfo member, out BurstCompileAttribute attribute) { }

	internal bool TryGetOptions(MemberInfo member, out string flagsOut, bool isForILPostProcessing = null, bool isForCompilerClient = null, bool deterministicCompilation = null) { }

}

