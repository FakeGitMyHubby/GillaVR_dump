namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal enum PassBreakReason : int
{
	NotOptimized = null,
	TargetSizeMismatch = null,
	NextPassReadsTexture = null,
	NextPassTargetsTexture = null,
	NonRasterPass = null,
	DifferentDepthTextures = null,
	AttachmentLimitReached = null,
	SubPassLimitReached = null,
	EndOfGraph = null,
	FRStateMismatch = null,
	DifferentShadingRateImages = null,
	DifferentShadingRateStates = null,
	MultisampledShaderResolveMustBeLastPass = null,
	ExtendedFeatureFlagsIncompatible = null,
	PassMergingDisabled = null,
	BackbufferInMultipleRenderTargetsNotSupported = null,
	Merged = null,
	Count = null,
}

