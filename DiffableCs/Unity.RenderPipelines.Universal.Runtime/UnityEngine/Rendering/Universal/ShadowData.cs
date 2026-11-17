namespace UnityEngine.Rendering.Universal;

public struct ShadowData
{
	private ContextContainer frameData; //Field offset: 0x0

	internal bool additionalLightShadowsEnabled
	{
		 get { } //Length: 92
	}

	public int additionalLightsShadowmapHeight
	{
		 get { } //Length: 92
	}

	public int additionalLightsShadowmapWidth
	{
		 get { } //Length: 92
	}

	public List<Vector4> bias
	{
		 get { } //Length: 92
	}

	internal bool isKeywordAdditionalLightShadowsEnabled
	{
		 get { } //Length: 92
	}

	internal bool isKeywordSoftShadowsEnabled
	{
		 get { } //Length: 92
	}

	internal int mainLightRenderTargetHeight
	{
		 get { } //Length: 92
	}

	internal int mainLightRenderTargetWidth
	{
		 get { } //Length: 92
	}

	public float mainLightShadowCascadeBorder
	{
		 get { } //Length: 92
	}

	public int mainLightShadowCascadesCount
	{
		 get { } //Length: 92
	}

	public Vector3 mainLightShadowCascadesSplit
	{
		 get { } //Length: 92
	}

	public int mainLightShadowmapHeight
	{
		 get { } //Length: 92
	}

	public int mainLightShadowmapWidth
	{
		 get { } //Length: 92
	}

	internal int mainLightShadowResolution
	{
		 get { } //Length: 92
	}

	internal bool mainLightShadowsEnabled
	{
		 get { } //Length: 92
	}

	public List<int> resolution
	{
		 get { } //Length: 92
	}

	internal AdditionalLightsShadowAtlasLayout shadowAtlasLayout
	{
		 get { } //Length: 92
	}

	public int shadowmapDepthBufferBits
	{
		 get { } //Length: 92
	}

	public bool supportsAdditionalLightShadows
	{
		 get { } //Length: 92
	}

	public bool supportsMainLightShadows
	{
		 get { } //Length: 92
	}

	public bool supportsSoftShadows
	{
		 get { } //Length: 92
	}

	internal UniversalShadowData universalShadowData
	{
		 get { } //Length: 80
	}

	internal NativeArray<URPLightShadowCullingInfos> visibleLightsShadowCullingInfos
	{
		 get { } //Length: 92
	}

	internal ShadowData(ContextContainer frameData) { }

	internal bool get_additionalLightShadowsEnabled() { }

	public int get_additionalLightsShadowmapHeight() { }

	public int get_additionalLightsShadowmapWidth() { }

	public List<Vector4> get_bias() { }

	internal bool get_isKeywordAdditionalLightShadowsEnabled() { }

	internal bool get_isKeywordSoftShadowsEnabled() { }

	internal int get_mainLightRenderTargetHeight() { }

	internal int get_mainLightRenderTargetWidth() { }

	public float get_mainLightShadowCascadeBorder() { }

	public int get_mainLightShadowCascadesCount() { }

	public Vector3 get_mainLightShadowCascadesSplit() { }

	public int get_mainLightShadowmapHeight() { }

	public int get_mainLightShadowmapWidth() { }

	internal int get_mainLightShadowResolution() { }

	internal bool get_mainLightShadowsEnabled() { }

	public List<int> get_resolution() { }

	internal AdditionalLightsShadowAtlasLayout get_shadowAtlasLayout() { }

	public int get_shadowmapDepthBufferBits() { }

	public bool get_supportsAdditionalLightShadows() { }

	public bool get_supportsMainLightShadows() { }

	public bool get_supportsSoftShadows() { }

	internal UniversalShadowData get_universalShadowData() { }

	internal NativeArray<URPLightShadowCullingInfos> get_visibleLightsShadowCullingInfos() { }

}

