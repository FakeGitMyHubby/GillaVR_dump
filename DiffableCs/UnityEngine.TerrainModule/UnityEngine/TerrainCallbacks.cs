namespace UnityEngine;

[MovedFrom("UnityEngine.Experimental.TerrainAPI")]
public static class TerrainCallbacks
{
	public delegate HeightmapChangedCallback
	{

		public HeightmapChangedCallback(object object, nint method) { }

		public virtual void Invoke(Terrain terrain, RectInt heightRegion, bool synched) { }

	}

	[CompilerGenerated]
	private static HeightmapChangedCallback heightmapChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static TextureChangedCallback textureChanged; //Field offset: 0x8

	[RequiredByNativeCode]
	internal static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched) { }

	[RequiredByNativeCode]
	internal static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched) { }

}

