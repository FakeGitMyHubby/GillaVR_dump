namespace UnityEngine;

public static class TerrainCallbacks
{
	public delegate HeightmapChangedCallback
	{

		public HeightmapChangedCallback(object object, nint method) { }

		public virtual void Invoke(Terrain terrain, RectInt heightRegion, bool synched) { }

	}

	private static HeightmapChangedCallback heightmapChanged; //Field offset: 0x0
	private static TextureChangedCallback textureChanged; //Field offset: 0x8

	internal static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched) { }

	internal static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched) { }

}

