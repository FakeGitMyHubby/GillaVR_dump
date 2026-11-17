namespace UnityEngine.Rendering;

internal struct InternalGPUResidentDrawerSettings
{
	public static readonly InternalGPUResidentDrawerSettings Default; //Field offset: 0x0
	public RenderPipelineAsset renderPipelineAsset; //Field offset: 0x0
	public GPUResidentDrawerResources resources; //Field offset: 0x8
	public OnCullingCompleteCallback onCompleteCallback; //Field offset: 0x10
	public bool isManagedByUnitTest; //Field offset: 0x18

	private static InternalGPUResidentDrawerSettings() { }

}

