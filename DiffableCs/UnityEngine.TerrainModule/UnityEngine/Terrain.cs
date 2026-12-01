namespace UnityEngine;

public sealed class Terrain : Behaviour
{

	public static Terrain[] activeTerrains
	{
		 get { } //Length: 40
	}

	public bool allowAutoConnect
	{
		 get { } //Length: 120
	}

	public int groupingID
	{
		 get { } //Length: 120
	}

	public TerrainData terrainData
	{
		 get { } //Length: 148
	}

	public Terrain() { }

	public static Terrain[] get_activeTerrains() { }

	public bool get_allowAutoConnect() { }

	private static bool get_allowAutoConnect_Injected(nint _unity_self) { }

	public int get_groupingID() { }

	private static int get_groupingID_Injected(nint _unity_self) { }

	public TerrainData get_terrainData() { }

	private static nint get_terrainData_Injected(nint _unity_self) { }

	public void SetNeighbors(Terrain left, Terrain top, Terrain right, Terrain bottom) { }

	private static void SetNeighbors_Injected(nint _unity_self, nint left, nint top, nint right, nint bottom) { }

}

