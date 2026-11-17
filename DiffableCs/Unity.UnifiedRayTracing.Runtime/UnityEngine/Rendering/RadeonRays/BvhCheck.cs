namespace UnityEngine.Rendering.RadeonRays;

internal class BvhCheck
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	public class VertexBuffers
	{
		public GraphicsBuffer vertices; //Field offset: 0x10
		public GraphicsBuffer indices; //Field offset: 0x18
		public uint vertexBufferOffset; //Field offset: 0x20
		public uint vertexCount; //Field offset: 0x24
		public uint vertexStride; //Field offset: 0x28
		public uint indexBufferOffset; //Field offset: 0x2C
		public IndexFormat indexFormat; //Field offset: 0x30
		public uint indexCount; //Field offset: 0x34

		public VertexBuffers() { }

	}

	private sealed class VertexBuffersCPU
	{
		public float[] vertices; //Field offset: 0x10
		public uint[] indices; //Field offset: 0x18
		public uint vertexStride; //Field offset: 0x20

		public VertexBuffersCPU() { }

	}

	private const uint kInvalidID = null; //Field offset: 0x0

	public BvhCheck() { }

	private static double CheckConsistency(VertexBuffers bvhVertexBuffers, GraphicsBuffer bvhBuffer, uint bvhBufferOffset, GraphicsBuffer bvhLeavesBuffer, uint bvhLeavesBufferOffset, BvhHeader header, uint primitiveCount) { }

	private static double CheckConsistency(VertexBuffers bvhVertexBuffers, GraphicsBuffer bvhBuffer, uint bvhBufferOffset, GraphicsBuffer bvhLeavesBuffer, uint bvhLeavesBufferOffset, uint primitiveCount) { }

	public static double CheckConsistency(VertexBuffers bvhVertexBuffers, BottomLevelLevelAccelStruct bvh, uint primitiveCount) { }

	public static double CheckConsistency(GraphicsBuffer bvhBuffer, uint bvhBufferOffset, uint primitiveCount) { }

	public static VertexBuffers Convert(MeshBuildInfo info) { }

	private static VertexBuffersCPU DownloadVertexData(VertexBuffers vertexBuffers) { }

	public static int ExtractBits(uint value, int startBit, int count) { }

	private static AABB GetAabb(VertexBuffersCPU bvhVertexBuffers, BvhNode[] bvhNodes, uint4[] bvhLeafNodes, uint nodeAddr, bool isTopLevel) { }

	private static uint3 GetFaceIndices(uint[] indices, uint triangleIdx) { }

	public static uint GetLeafNodeFirstPrim(uint nodeAddr) { }

	public static uint GetLeafNodePrimCount(uint nodeAddr) { }

	private static Triangle GetTriangle(float[] vertices, uint stride, uint3 idx) { }

	private static float3 GetVertex(float[] vertices, uint stride, uint idx) { }

	public static bool IsLeafNode(uint nodeAddr) { }

	public static double NodeSahCost(uint nodeAddr, AABB nodeAabb, AABB parentAabb) { }

	public static double SurfaceArea(AABB aabb) { }

}

