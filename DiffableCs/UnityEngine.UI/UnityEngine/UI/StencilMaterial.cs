namespace UnityEngine.UI;

public static class StencilMaterial
{
	private enum Axis : int
	{
		Horizontal = null,
		Vertical = null,
	}

	private static List<MatEntry> m_List; //Field offset: 0x0

	private static StencilMaterial() { }

	[EditorBrowsable(1)]
	[Obsolete("Use Material.Add instead.", True)]
	public static Material Add(Material baseMat, int stencilID) { }

	public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask) { }

	public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask, int readMask, int writeMask) { }

	public static void ClearAll() { }

	private static void LogWarningWhenNotInBatchmode(string warning, Object context) { }

	public static void Remove(Material customMat) { }

}

