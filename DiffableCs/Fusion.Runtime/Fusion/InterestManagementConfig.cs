namespace Fusion;

public class InterestManagementConfig
{
	[Range(4, 128)]
	public int AreaOfInterestCellSize; //Field offset: 0x10
	public Vector3Int AreaOfInterestCellGridSize; //Field offset: 0x14

	public InterestManagementConfig() { }

	public static bool CheckCellHashIntOverflow(int x, int y, int z) { }

	internal void Validate() { }

}

