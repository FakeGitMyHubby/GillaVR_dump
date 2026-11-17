namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal enum LoadReason : int
{
	InvalidReason = null,
	LoadImported = null,
	LoadPreviouslyWritten = null,
	ClearImported = null,
	ClearCreated = null,
	FullyRewritten = null,
	Count = null,
}

