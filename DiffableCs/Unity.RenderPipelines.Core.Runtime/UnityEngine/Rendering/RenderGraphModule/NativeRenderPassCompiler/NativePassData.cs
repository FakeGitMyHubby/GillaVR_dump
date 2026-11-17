namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct NativePassData
{
	public FixedAttachmentArray<LoadAudit> loadAudit; //Field offset: 0x0
	public FixedAttachmentArray<StoreAudit> storeAudit; //Field offset: 0x44
	public PassBreakAudit breakAudit; //Field offset: 0xC8
	public FixedAttachmentArray<PassFragmentData> fragments; //Field offset: 0xD0
	public FixedAttachmentArray<NativePassAttachment> attachments; //Field offset: 0x194
	public int firstGraphPass; //Field offset: 0x298
	public int lastGraphPass; //Field offset: 0x29C
	public int numGraphPasses; //Field offset: 0x2A0
	public int firstCompactedNonCulledRasterPass; //Field offset: 0x2A4
	public int lastCompactedNonCulledRasterPass; //Field offset: 0x2A8
	public int firstNativeSubPass; //Field offset: 0x2AC
	public int numNativeSubPasses; //Field offset: 0x2B0
	public int width; //Field offset: 0x2B4
	public int height; //Field offset: 0x2B8
	public int volumeDepth; //Field offset: 0x2BC
	public int samples; //Field offset: 0x2C0
	public int shadingRateImageIndex; //Field offset: 0x2C4
	public bool hasDepth; //Field offset: 0x2C8
	public bool hasFoveatedRasterization; //Field offset: 0x2C9
	public bool hasShadingRateStates; //Field offset: 0x2CA
	public ExtendedFeatureFlags extendedFeatureFlags; //Field offset: 0x2CC
	public ShadingRateFragmentSize shadingRateFragmentSize; //Field offset: 0x2D0
	public ShadingRateCombiner primitiveShadingRateCombiner; //Field offset: 0x2D4
	public ShadingRateCombiner fragmentShadingRateCombiner; //Field offset: 0x2D8

	public bool hasShadingRateImage
	{
		 get { } //Length: 16
	}

	public NativePassData(ref PassData pass, CompilerContextData ctx) { }

	private void AddDepthAttachmentFirstDuringMerge(CompilerContextData contextData, in PassFragmentData depthAttachment) { }

	private static bool AreExtendedFeatureFlagsCompatible(ExtendedFeatureFlags flags0, ExtendedFeatureFlags flags1) { }

	public static PassBreakAudit CanMerge(CompilerContextData contextData, int activeNativePassId, int passIdToMerge) { }

	private static bool CanMergeBackBufferAndCustomRenderTargets(CompilerContextData contextData, ref NativePassData nativePass, ref PassData passToMerge, int passIdToMerge) { }

	private static bool CanMergeMSAASamples(ref NativePassData nativePass, ref PassData passToMerge) { }

	private static bool CanMergeNativeSubPass(CompilerContextData contextData, ref NativePassData nativePass, ref PassData passToMerge) { }

	public void Clear() { }

	public bool get_hasShadingRateImage() { }

	[IsReadOnly]
	public void GetGraphPassNames(CompilerContextData ctx, DynamicArray<Name> dest) { }

	public SubPassFlags GetSubPassFlagForMerging() { }

	[IsReadOnly]
	public ReadOnlySpan<PassData> GraphPasses(CompilerContextData ctx) { }

	[IsReadOnly]
	public bool IsValid() { }

	public static void SetPassStatesForNativePass(CompilerContextData contextData, int nativePassId) { }

	private static bool TotalAttachmentsSizeExceedPixelStorageLimit(CompilerContextData contextData, ref NativePassData nativePass, ref FixedAttachmentArray<PassFragmentData> attachmentsToTryAdding) { }

	public static PassBreakAudit TryMerge(CompilerContextData contextData, int activeNativePassId, int passIdToMerge) { }

	public static void TryMergeNativeSubPass(CompilerContextData contextData, ref NativePassData nativePass, ref PassData passToMerge) { }

}

