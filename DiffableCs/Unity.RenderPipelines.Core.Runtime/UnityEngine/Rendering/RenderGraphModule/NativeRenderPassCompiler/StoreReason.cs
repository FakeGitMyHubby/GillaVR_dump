namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal enum StoreReason : int
{
	InvalidReason = null,
	StoreImported = null,
	StoreUsedByLaterPass = null,
	DiscardImported = null,
	DiscardUnused = null,
	DiscardBindMs = null,
	NoMSAABuffer = null,
	Count = null,
}

