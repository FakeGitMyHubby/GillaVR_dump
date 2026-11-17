namespace UnityEngine.Rendering;

[Flags]
internal enum MeshRendererComponentMask : int
{
	None = null,
	LocalToWorld = null,
	PrevLocalToWorld = null,
	Mesh = null,
	Material = null,
	SubMeshStartIndex = null,
	LocalBounds = null,
	RendererSettings = null,
	ParentLODGroup = null,
	LODMask = null,
	MeshLodSettings = null,
	Lightmap = null,
	RendererPriority = null,
	SceneCullingMask = null,
	RenderingEnabled = null,
	GPUComponent = null,
}

