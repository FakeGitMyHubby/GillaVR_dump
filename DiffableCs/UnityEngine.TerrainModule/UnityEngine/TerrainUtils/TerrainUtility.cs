namespace UnityEngine.TerrainUtils;

[MovedFrom("UnityEngine.Experimental.TerrainAPI")]
public static class TerrainUtility
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public bool onlyAutoConnectedTerrains; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public int groupID; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <CreateFromPlacement>b__0(Terrain x) { }

	}


	[RequiredByNativeCode]
	public static void AutoConnect() { }

	internal static void ClearConnectivity() { }

	internal static Dictionary<int, TerrainMap> CollectTerrains(bool onlyAutoConnectedTerrains = null) { }

	internal static bool ValidTerrainsExist() { }

}

