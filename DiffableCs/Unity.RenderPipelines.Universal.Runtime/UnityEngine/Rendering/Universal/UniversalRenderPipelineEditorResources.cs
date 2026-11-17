namespace UnityEngine.Rendering.Universal;

[Obsolete("Moved to GraphicsSettings. #from(2023.3)")]
public class UniversalRenderPipelineEditorResources : ScriptableObject
{
	[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
	[ReloadGroup]
	public sealed class ShaderResources
	{
		[Reload("Shaders/XR/XROcclusionMesh.shader", 1)]
		public Shader xrOcclusionMeshPS; //Field offset: 0x10
		[Reload("Shaders/XR/XRMirrorView.shader", 1)]
		public Shader xrMirrorViewPS; //Field offset: 0x18

		public ShaderResources() { }

	}

	[Obsolete("UniversalRenderPipelineEditorResources.ShaderResources is obsolete GraphicsSettings.TryGetRenderPipelineSettings<UniversalRenderPipelineEditorShaders>(). #from(2023.3)")]
	[ReloadGroup]
	public sealed class ShaderResources
	{
		[Reload("Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph", 1)]
		public Shader autodeskInteractivePS; //Field offset: 0x10
		[Reload("Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph", 1)]
		public Shader autodeskInteractiveTransparentPS; //Field offset: 0x18
		[Reload("Shaders/AutodeskInteractive/AutodeskInteractiveMasked.shadergraph", 1)]
		public Shader autodeskInteractiveMaskedPS; //Field offset: 0x20
		[Reload("Shaders/Terrain/TerrainDetailLit.shader", 1)]
		public Shader terrainDetailLitPS; //Field offset: 0x28
		[Reload("Shaders/Terrain/WavingGrass.shader", 1)]
		public Shader terrainDetailGrassPS; //Field offset: 0x30
		[Reload("Shaders/Terrain/WavingGrassBillboard.shader", 1)]
		public Shader terrainDetailGrassBillboardPS; //Field offset: 0x38
		[Reload("Shaders/Nature/SpeedTree7.shader", 1)]
		public Shader defaultSpeedTree7PS; //Field offset: 0x40
		[Reload("Shaders/Nature/SpeedTree8_PBRLit.shadergraph", 1)]
		public Shader defaultSpeedTree8PS; //Field offset: 0x48

		public ShaderResources() { }

	}

	[Obsolete("UniversalRenderPipelineEditorResources.ShaderResources is obsolete GraphicsSettings.TryGetRenderPipelineSettings<UniversalRenderPipelineEditorShaders>(). #from(2023.3)")]
	public ShaderResources shaders; //Field offset: 0x18
	[Obsolete("UniversalRenderPipelineEditorResources.MaterialResources is obsolete GraphicsSettings.TryGetRenderPipelineSettings<UniversalRenderPipelineEditorMaterials>(). #from(2023.3)")]
	public MaterialResources materials; //Field offset: 0x20

	public UniversalRenderPipelineEditorResources() { }

}

