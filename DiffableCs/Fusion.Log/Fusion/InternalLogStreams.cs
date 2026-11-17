namespace Fusion;

public static class InternalLogStreams
{
	[CanBeNull]
	public static DebugLogStream LogDebug; //Field offset: 0x0
	[CanBeNull]
	public static LogStream LogInfo; //Field offset: 0x8
	[CanBeNull]
	public static LogStream LogWarn; //Field offset: 0x10
	[CanBeNull]
	public static LogStream LogError; //Field offset: 0x18
	[CanBeNull]
	public static LogStream LogException; //Field offset: 0x20
	[CanBeNull]
	public static TraceLogStream LogTrace; //Field offset: 0x28
	[CanBeNull]
	internal static TraceLogStream LogTraceStun; //Field offset: 0x30
	[CanBeNull]
	internal static TraceLogStream LogTraceObject; //Field offset: 0x38
	[CanBeNull]
	internal static TraceLogStream LogTraceNetwork; //Field offset: 0x40
	[CanBeNull]
	internal static TraceLogStream LogTracePrefab; //Field offset: 0x48
	[CanBeNull]
	internal static TraceLogStream LogTraceSceneInfo; //Field offset: 0x50
	[CanBeNull]
	internal static TraceLogStream LogTraceSceneManager; //Field offset: 0x58
	[CanBeNull]
	internal static TraceLogStream LogTraceSimulationMessage; //Field offset: 0x60
	[CanBeNull]
	internal static TraceLogStream LogTraceHostMigration; //Field offset: 0x68
	[CanBeNull]
	internal static TraceLogStream LogTraceEncryption; //Field offset: 0x70
	[CanBeNull]
	internal static TraceLogStream LogTraceDummyTraffic; //Field offset: 0x78
	[CanBeNull]
	internal static TraceLogStream LogTraceRealtime; //Field offset: 0x80
	[CanBeNull]
	internal static TraceLogStream LogTraceMemoryTrack; //Field offset: 0x88
	[CanBeNull]
	internal static TraceLogStream LogTraceAreaOfInterest; //Field offset: 0x90
	[CanBeNull]
	internal static TraceLogStream LogTraceSnapshots; //Field offset: 0x98
	[CanBeNull]
	internal static TraceLogStream LogTraceTime; //Field offset: 0xA0
	[CanBeNull]
	internal static TraceLogStream LogTraceSendRecv; //Field offset: 0xA8
	[CanBeNull]
	internal static TraceLogStream LogTracePools; //Field offset: 0xB0
	[CanBeNull]
	internal static TraceLogStream LogTraceParent; //Field offset: 0xB8
	[CanBeNull]
	internal static TraceLogStream LogTraceForecast; //Field offset: 0xC0
	[CanBeNull]
	internal static TraceLogStream LogTraceAutomatedRun; //Field offset: 0xC8
	[CanBeNull]
	internal static TraceLogStream LogTracePluginVersion; //Field offset: 0xD0
	[CanBeNull]
	internal static TraceLogStream LogTraceLagCompensation; //Field offset: 0xD8
	[CanBeNull]
	internal static TraceLogStream LogTraceCloudServices; //Field offset: 0xE0

}

