namespace UnityEngine.XR.OpenXR.Features.RuntimeDebugger;

public class RuntimeDebuggerOpenXRFeature : OpenXRFeature
{
	internal static readonly Guid kEditorToPlayerRequestDebuggerOutput; //Field offset: 0x0
	private const string Library = null; //Field offset: 0x0
	internal static readonly Guid kPlayerToEditorSendDebuggerOutput; //Field offset: 0x10
	public uint cacheSize; //Field offset: 0x6C
	public uint perThreadCacheSize; //Field offset: 0x70
	private uint lutOffset; //Field offset: 0x74

	private static RuntimeDebuggerOpenXRFeature() { }

	public RuntimeDebuggerOpenXRFeature() { }

	protected override nint HookGetInstanceProcAddr(nint func) { }

	private static void Native_EndDataAccess() { }

	private static bool Native_GetDataForRead(out nint ptr, out uint size) { }

	private static void Native_GetLUTData(out nint ptr, out uint size, uint offset) { }

	private static nint Native_HookGetInstanceProcAddr(nint func, uint cacheSize, uint perThreadCacheSize) { }

	private static void Native_StartDataAccess() { }

	internal void RecvMsg(MessageEventArgs args) { }

}

