namespace UnityEngine.Rendering.Universal;

[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
[ReloadGroup]
public sealed class ShaderResources
{
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/Blit.shader", 1)]
	public Shader blitPS; //Field offset: 0x10
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/CopyDepth.shader", 1)]
	public Shader copyDepthPS; //Field offset: 0x18
	[Obsolete("Obsolete, this feature will be supported by new 'ScreenSpaceShadows' renderer feature. #from(2023.3) #breakingFrom(2023.3)", True)]
	public Shader screenSpaceShadowPS; //Field offset: 0x20
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/Sampling.shader", 1)]
	public Shader samplingPS; //Field offset: 0x28
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/StencilDeferred.shader", 1)]
	public Shader stencilDeferredPS; //Field offset: 0x30
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/FallbackError.shader", 1)]
	public Shader fallbackErrorPS; //Field offset: 0x38
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/FallbackLoading.shader", 1)]
	public Shader fallbackLoadingPS; //Field offset: 0x40
	[Obsolete("Use fallbackErrorPS instead. #from(2023.3) #breakingFrom(2023.3)", True)]
	public Shader materialErrorPS; //Field offset: 0x48
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/CoreBlit.shader", 1)]
	[SerializeField]
	internal Shader coreBlitPS; //Field offset: 0x50
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/CoreBlitColorAndDepth.shader", 1)]
	[SerializeField]
	internal Shader coreBlitColorAndDepthPS; //Field offset: 0x58
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/Utils/BlitHDROverlay.shader", 1)]
	[SerializeField]
	internal Shader blitHDROverlay; //Field offset: 0x60
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/CameraMotionVectors.shader", 1)]
	public Shader cameraMotionVector; //Field offset: 0x68
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/PostProcessing/LensFlareScreenSpace.shader", 1)]
	public Shader screenSpaceLensFlare; //Field offset: 0x70
	[Obsolete("Moved to UniversalRenderPipelineRuntimeShaders on GraphicsSettings. #from(2023.3)")]
	[Reload("Shaders/PostProcessing/LensFlareDataDriven.shader", 1)]
	public Shader dataDrivenLensFlare; //Field offset: 0x78

	public ShaderResources() { }

}

