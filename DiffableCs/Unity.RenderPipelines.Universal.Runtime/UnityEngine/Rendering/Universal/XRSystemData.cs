namespace UnityEngine.Rendering.Universal;

public class XRSystemData : ScriptableObject
{
	public sealed class ProbeVolumeResources
	{
		public Shader probeVolumeDebugShader; //Field offset: 0x10
		public Shader probeVolumeFragmentationDebugShader; //Field offset: 0x18
		public Shader probeVolumeOffsetDebugShader; //Field offset: 0x20
		public Shader probeVolumeSamplingDebugShader; //Field offset: 0x28
		public Mesh probeSamplingDebugMesh; //Field offset: 0x30
		public Texture2D probeSamplingDebugTexture; //Field offset: 0x38
		public ComputeShader probeVolumeBlendStatesCS; //Field offset: 0x40

		public ProbeVolumeResources() { }

	}

	public ShaderResources shaders; //Field offset: 0x18

	public XRSystemData() { }

}

