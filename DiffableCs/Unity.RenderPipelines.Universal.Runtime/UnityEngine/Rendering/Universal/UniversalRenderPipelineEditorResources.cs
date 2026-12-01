namespace UnityEngine.Rendering.Universal;

public class UniversalRenderPipelineEditorResources : ScriptableObject
{
	public sealed class ShaderResources
	{
		public Shader xrOcclusionMeshPS; //Field offset: 0x10
		public Shader xrMirrorViewPS; //Field offset: 0x18

		public ShaderResources() { }

	}

	public sealed class ShaderResources
	{
		public Shader autodeskInteractivePS; //Field offset: 0x10
		public Shader autodeskInteractiveTransparentPS; //Field offset: 0x18
		public Shader autodeskInteractiveMaskedPS; //Field offset: 0x20
		public Shader terrainDetailLitPS; //Field offset: 0x28
		public Shader terrainDetailGrassPS; //Field offset: 0x30
		public Shader terrainDetailGrassBillboardPS; //Field offset: 0x38
		public Shader defaultSpeedTree7PS; //Field offset: 0x40
		public Shader defaultSpeedTree8PS; //Field offset: 0x48

		public ShaderResources() { }

	}

	public ShaderResources shaders; //Field offset: 0x18
	public MaterialResources materials; //Field offset: 0x20

	public UniversalRenderPipelineEditorResources() { }

}

