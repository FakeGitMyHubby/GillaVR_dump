namespace UnityEngine;

[NativeHeader("TerrainScriptingClasses.h")]
[NativeHeader("Modules/Terrain/Public/TerrainDataScriptingInterface.h")]
[UsedByNativeCode]
public sealed class TerrainData : Object
{
	public delegate TextureChangedCallback
	{

		public TextureChangedCallback(object object, nint method) { }

		public virtual void Invoke(Terrain terrain, string textureName, RectInt texelRegion, bool synched) { }

	}

	internal static readonly int k_MaximumResolution; //Field offset: 0x0
	internal static readonly int k_MinimumDetailResolutionPerPatch; //Field offset: 0x4
	internal static readonly int k_MaximumDetailResolutionPerPatch; //Field offset: 0x8
	internal static readonly int k_MaximumDetailPatchCount; //Field offset: 0xC
	internal static readonly int k_MinimumAlphamapResolution; //Field offset: 0x10
	internal static readonly int k_MaximumAlphamapResolution; //Field offset: 0x14
	internal static readonly int k_MinimumBaseMapResolution; //Field offset: 0x18
	internal static readonly int k_MaximumBaseMapResolution; //Field offset: 0x1C

	public int heightmapResolution
	{
		 get { } //Length: 4
	}

	public Vector3 heightmapScale
	{
		[NativeName("GetHeightmap().GetScale")]
		 get { } //Length: 188
	}

	public RenderTexture heightmapTexture
	{
		[NativeName("GetHeightmap().GetHeightmapTexture")]
		 get { } //Length: 184
	}

	public int holesResolution
	{
		 get { } //Length: 20
	}

	private int internalHeightmapResolution
	{
		[NativeName("GetHeightmap().GetResolution")]
		 get { } //Length: 156
	}

	public Vector3 size
	{
		[NativeName("GetHeightmap().GetSize")]
		 get { } //Length: 188
	}

	public TreeInstance[] treeInstances
	{
		 get { } //Length: 4
	}

	public TreePrototype[] treePrototypes
	{
		[FreeFunction("TerrainDataScriptingInterface::GetTreePrototypes", HasExplicitThis = True)]
		 get { } //Length: 156
	}

	internal Terrain[] users
	{
		 get { } //Length: 156
	}

	private static TerrainData() { }

	public int get_heightmapResolution() { }

	[NativeName("GetHeightmap().GetScale")]
	public Vector3 get_heightmapScale() { }

	private static void get_heightmapScale_Injected(nint _unity_self, out Vector3 ret) { }

	[NativeName("GetHeightmap().GetHeightmapTexture")]
	public RenderTexture get_heightmapTexture() { }

	private static nint get_heightmapTexture_Injected(nint _unity_self) { }

	public int get_holesResolution() { }

	[NativeName("GetHeightmap().GetResolution")]
	private int get_internalHeightmapResolution() { }

	private static int get_internalHeightmapResolution_Injected(nint _unity_self) { }

	[NativeName("GetHeightmap().GetSize")]
	public Vector3 get_size() { }

	private static void get_size_Injected(nint _unity_self, out Vector3 ret) { }

	public TreeInstance[] get_treeInstances() { }

	[FreeFunction("TerrainDataScriptingInterface::GetTreePrototypes", HasExplicitThis = True)]
	public TreePrototype[] get_treePrototypes() { }

	private static TreePrototype[] get_treePrototypes_Injected(nint _unity_self) { }

	internal Terrain[] get_users() { }

	private static Terrain[] get_users_Injected(nint _unity_self) { }

	[NativeName("GetSplatDatabase().GetAlphamapResolution")]
	[RequiredByNativeCode]
	internal float GetAlphamapResolutionInternal() { }

	private static float GetAlphamapResolutionInternal_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("TerrainDataScriptingInterface", 2)]
	private static int GetBoundaryValue(BoundaryValueType type) { }

	public float[,] GetHeights(int xBase, int yBase, int width, int height) { }

	public bool[,] GetHoles(int xBase, int yBase, int width, int height) { }

	[FreeFunction("TerrainDataScriptingInterface::GetHeights", HasExplicitThis = True)]
	private void Internal_GetHeights(int xBase, int yBase, int width, int height, float[,] heights) { }

	private static void Internal_GetHeights_Injected(nint _unity_self, int xBase, int yBase, int width, int height, ref ManagedSpanWrapper heights) { }

	[FreeFunction("TerrainDataScriptingInterface::GetHoles", HasExplicitThis = True)]
	private void Internal_GetHoles(int xBase, int yBase, int width, int height, bool[,] holes) { }

	private static void Internal_GetHoles_Injected(nint _unity_self, int xBase, int yBase, int width, int height, ref ManagedSpanWrapper holes) { }

	[NativeName("GetTreeDatabase().GetInstances")]
	private TreeInstance[] Internal_GetTreeInstances() { }

	private static void Internal_GetTreeInstances_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

}

