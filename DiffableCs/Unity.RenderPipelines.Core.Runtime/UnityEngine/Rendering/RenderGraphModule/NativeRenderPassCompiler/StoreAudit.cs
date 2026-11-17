namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {passId} / MSAA {msaaReason} : {msaaPassId}")]
[IsReadOnly]
internal struct StoreAudit
{
	public static readonly string[] StoreReasonMessages; //Field offset: 0x0
	public readonly StoreReason reason; //Field offset: 0x0
	public readonly int passId; //Field offset: 0x4
	public readonly StoreReason msaaReason; //Field offset: 0x8
	public readonly int msaaPassId; //Field offset: 0xC

	private static StoreAudit() { }

	public StoreAudit(StoreReason setReason, int setPassId = null, StoreReason setMsaaReason = null, int setMsaaPassId = null) { }

}

