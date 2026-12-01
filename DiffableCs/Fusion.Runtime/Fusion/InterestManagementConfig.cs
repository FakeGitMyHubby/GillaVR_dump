namespace Fusion;

public class InterestManagementConfig
{
	public int AreaOfInterestCellSize; //Field offset: 0x10
	public Vector3Int AreaOfInterestCellGridSize; //Field offset: 0x14

	public InterestManagementConfig() { }

	public static bool CheckCellHashIntOverflow(int x, int y, int z) { }

	internal void Validate() { }

}

