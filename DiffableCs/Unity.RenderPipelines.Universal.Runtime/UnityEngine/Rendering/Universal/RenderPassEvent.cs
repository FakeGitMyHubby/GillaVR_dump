namespace UnityEngine.Rendering.Universal;

public enum RenderPassEvent : int
{
	BeforeRendering = null,
	BeforeRenderingShadows = null,
	AfterRenderingShadows = null,
	BeforeRenderingPrePasses = null,
	AfterRenderingPrePasses = null,
	BeforeRenderingGbuffer = null,
	AfterRenderingGbuffer = null,
	BeforeRenderingDeferredLights = null,
	AfterRenderingDeferredLights = null,
	BeforeRenderingOpaques = null,
	AfterRenderingOpaques = null,
	BeforeRenderingSkybox = null,
	AfterRenderingSkybox = null,
	BeforeRenderingTransparents = null,
	AfterRenderingTransparents = null,
	BeforeRenderingPostProcessing = null,
	AfterRenderingPostProcessing = null,
	AfterRendering = null,
}

