namespace UnityEngine.Rendering.Universal;

[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
public class XRSystemData : ScriptableObject
{
	[Obsolete("Probe volume debug resource are now in the ProbeVolumeDebugResources class. #from(2023.3)")]
	[ReloadGroup]
	public sealed class ProbeVolumeResources
	{
		[Obsolete("This shader is now in the ProbeVolumeDebugResources class. #from(2023.3)")]
		public Shader probeVolumeDebugShader; //Field offset: 0x10
		[Obsolete("This shader is now in the ProbeVolumeDebugResources class. #from(2023.3)")]
		public Shader probeVolumeFragmentationDebugShader; //Field offset: 0x18
		[Obsolete("This shader is now in the ProbeVolumeDebugResources class. #from(2023.3)")]
		public Shader probeVolumeOffsetDebugShader; //Field offset: 0x20
		[Obsolete("This shader is now in the ProbeVolumeDebugResources class. #from(2023.3)")]
		public Shader probeVolumeSamplingDebugShader; //Field offset: 0x28
		[Obsolete("This shader is now in the ProbeVolumeDebugResources class. #from(2023.3)")]
		public Mesh probeSamplingDebugMesh; //Field offset: 0x30
		[Obsolete("This shader is now in the ProbeVolumeDebugResources class. #from(2023.3)")]
		public Texture2D probeSamplingDebugTexture; //Field offset: 0x38
		[Obsolete("This shader is now in the ProbeVolumeRuntimeResources class. #from(2023.3)")]
		public ComputeShader probeVolumeBlendStatesCS; //Field offset: 0x40

		public ProbeVolumeResources() { }

	}

	[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
	public ShaderResources shaders; //Field offset: 0x18

	public XRSystemData() { }

}

