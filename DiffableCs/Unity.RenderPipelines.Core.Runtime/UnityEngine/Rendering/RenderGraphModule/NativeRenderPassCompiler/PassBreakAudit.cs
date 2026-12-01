namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct PassBreakAudit
{
	public static readonly string[] BreakReasonMessages; //Field offset: 0x0
	public readonly PassBreakReason reason; //Field offset: 0x0
	public readonly int breakPass; //Field offset: 0x4

	private static PassBreakAudit() { }

	public PassBreakAudit(PassBreakReason reason, int breakPass) { }

}

