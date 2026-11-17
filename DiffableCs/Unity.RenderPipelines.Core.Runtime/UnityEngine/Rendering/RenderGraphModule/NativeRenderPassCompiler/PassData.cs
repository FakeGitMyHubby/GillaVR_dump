namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct PassData
{
	public int passId; //Field offset: 0x0
	public RenderGraphPassType type; //Field offset: 0x4
	public bool hasFoveatedRasterization; //Field offset: 0x8
	public ExtendedFeatureFlags extendedFeatureFlags; //Field offset: 0xC
	public int tag; //Field offset: 0x10
	public ShadingRateFragmentSize shadingRateFragmentSize; //Field offset: 0x14
	public ShadingRateCombiner primitiveShadingRateCombiner; //Field offset: 0x18
	public ShadingRateCombiner fragmentShadingRateCombiner; //Field offset: 0x1C
	public PassMergeState mergeState; //Field offset: 0x20
	public int nativePassIndex; //Field offset: 0x24
	public int nativeSubPassIndex; //Field offset: 0x28
	public int firstInput; //Field offset: 0x2C
	public int numInputs; //Field offset: 0x30
	public int firstOutput; //Field offset: 0x34
	public int numOutputs; //Field offset: 0x38
	public int firstFragment; //Field offset: 0x3C
	public int numFragments; //Field offset: 0x40
	public int firstFragmentInput; //Field offset: 0x44
	public int numFragmentInputs; //Field offset: 0x48
	public int firstSampledOnlyRaster; //Field offset: 0x4C
	public int numSampledOnlyRaster; //Field offset: 0x50
	public int firstRandomAccessResource; //Field offset: 0x54
	public int numRandomAccessResources; //Field offset: 0x58
	public int firstCreate; //Field offset: 0x5C
	public int numCreated; //Field offset: 0x60
	public int firstDestroy; //Field offset: 0x64
	public int numDestroyed; //Field offset: 0x68
	public int shadingRateImageIndex; //Field offset: 0x6C
	public int fragmentInfoWidth; //Field offset: 0x70
	public int fragmentInfoHeight; //Field offset: 0x74
	public int fragmentInfoVolumeDepth; //Field offset: 0x78
	public int fragmentInfoSamples; //Field offset: 0x7C
	public int waitOnGraphicsFencePassId; //Field offset: 0x80
	public int awaitingMyGraphicsFencePassId; //Field offset: 0x84
	public bool asyncCompute; //Field offset: 0x88
	public bool hasSideEffects; //Field offset: 0x89
	public bool culled; //Field offset: 0x8A
	public bool beginNativeSubpass; //Field offset: 0x8B
	public bool fragmentInfoValid; //Field offset: 0x8C
	public bool fragmentInfoHasDepth; //Field offset: 0x8D
	public bool insertGraphicsFence; //Field offset: 0x8E
	public bool hasShadingRateStates; //Field offset: 0x8F

	public bool fragmentInfoHasShadingRateImage
	{
		 get { } //Length: 16
	}

	public PassData(in RenderGraphPass pass, int passIndex) { }

	internal void AddFirstUse(in ResourceHandle h, CompilerContextData ctx) { }

	internal void AddLastUse(in ResourceHandle h, CompilerContextData ctx) { }

	internal void AddRandomAccessResource() { }

	internal void DisconnectFromResources(CompilerContextData ctx, Stack<ResourceHandle> unusedVersionedResourceIdCullingStack = null, int type = null) { }

	[IsReadOnly]
	public ReadOnlySpan<ResourceHandle> FirstUsedResources(CompilerContextData ctx) { }

	[IsReadOnly]
	public ReadOnlySpan<PassFragmentData> FragmentInputs(CompilerContextData ctx) { }

	[IsReadOnly]
	public ReadOnlySpan<PassFragmentData> Fragments(CompilerContextData ctx) { }

	public bool get_fragmentInfoHasShadingRateImage() { }

	public Name GetName(CompilerContextData ctx) { }

	[IsReadOnly]
	public ReadOnlySpan<PassInputData> Inputs(CompilerContextData ctx) { }

	[IsReadOnly]
	internal bool IsUsedAsFragment(in ResourceHandle h, CompilerContextData ctx) { }

	[IsReadOnly]
	public ReadOnlySpan<ResourceHandle> LastUsedResources(CompilerContextData ctx) { }

	[IsReadOnly]
	public ReadOnlySpan<PassOutputData> Outputs(CompilerContextData ctx) { }

	public ReadOnlySpan<PassRandomWriteData> RandomWriteTextures(CompilerContextData ctx) { }

	public void ResetAndInitialize(in RenderGraphPass pass, int passIndex) { }

	[IsReadOnly]
	public ReadOnlySpan<ResourceHandle> SampledTexturesIfRaster(CompilerContextData ctx) { }

	[IsReadOnly]
	public PassFragmentData ShadingRateImage(CompilerContextData ctx) { }

	internal void TryAddFragment(in ResourceHandle h, CompilerContextData ctx, out string errorMessage) { }

	internal void TryAddFragmentInput(in ResourceHandle h, CompilerContextData ctx, out string errorMessage) { }

	private bool TrySetupAndValidateFragmentInfo(in ResourceHandle h, CompilerContextData ctx, out string errorMessage) { }

}

