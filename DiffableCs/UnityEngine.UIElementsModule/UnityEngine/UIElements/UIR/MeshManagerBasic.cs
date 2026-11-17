namespace UnityEngine.UIElements.UIR;

internal sealed class MeshManagerBasic : MeshManager
{

	public MeshManagerBasic(uint initialVertexCapacity, uint initialIndexCapacity, GpuUpdaterType gpuUpdaterType) { }

	protected override void Dispose(bool disposing) { }

	public override void Free(MeshHandle mesh) { }

	public override void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex> vertexData) { }

	public override void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset) { }

}

