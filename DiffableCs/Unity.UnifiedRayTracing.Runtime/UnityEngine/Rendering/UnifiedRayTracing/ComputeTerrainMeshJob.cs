namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct ComputeTerrainMeshJob : T
{
	public NativeArray<float> heightmap; //Field offset: 0x0
	public NativeArray<bool> holes; //Field offset: 0x10
	public int width; //Field offset: 0x20
	public int height; //Field offset: 0x24
	public float3 heightmapScale; //Field offset: 0x28
	public NativeArray<float3> positions; //Field offset: 0x38
	public NativeArray<float2> uvs; //Field offset: 0x48
	public NativeArray<float3> normals; //Field offset: 0x58
	public NativeArray<int> indices; //Field offset: 0x68

	private static float3 CalculateTerrainNormal(NativeArray<float> heightmap, int x, int y, int width, int height, float3 scale) { }

	public void DisposeArrays() { }

	public void Execute(int index) { }

	private static float SampleHeight(int x, int y, int width, int height, NativeArray<float> heightmap, float scale) { }

}

