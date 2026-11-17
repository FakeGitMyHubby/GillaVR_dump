namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {passId}")]
[IsReadOnly]
internal struct LoadAudit
{
	public static readonly string[] LoadReasonMessages; //Field offset: 0x0
	public readonly LoadReason reason; //Field offset: 0x0
	public readonly int passId; //Field offset: 0x4

	private static LoadAudit() { }

	public LoadAudit(LoadReason setReason, int setPassId = null) { }

}

