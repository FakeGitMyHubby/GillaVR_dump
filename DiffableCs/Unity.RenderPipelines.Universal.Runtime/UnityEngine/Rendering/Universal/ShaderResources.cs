namespace UnityEngine.Rendering.Universal;

public sealed class ShaderResources
{
	public Shader blitPS; //Field offset: 0x10
	public Shader copyDepthPS; //Field offset: 0x18
	public Shader screenSpaceShadowPS; //Field offset: 0x20
	public Shader samplingPS; //Field offset: 0x28
	public Shader stencilDeferredPS; //Field offset: 0x30
	public Shader fallbackErrorPS; //Field offset: 0x38
	public Shader fallbackLoadingPS; //Field offset: 0x40
	public Shader materialErrorPS; //Field offset: 0x48
	internal Shader coreBlitPS; //Field offset: 0x50
	internal Shader coreBlitColorAndDepthPS; //Field offset: 0x58
	internal Shader blitHDROverlay; //Field offset: 0x60
	public Shader cameraMotionVector; //Field offset: 0x68
	public Shader screenSpaceLensFlare; //Field offset: 0x70
	public Shader dataDrivenLensFlare; //Field offset: 0x78

	public ShaderResources() { }

}

