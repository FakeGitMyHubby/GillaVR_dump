namespace UnityEngine.Rendering;

internal static class DefaultShaderPropertyID
{
	public static readonly int unity_SHCoefficients; //Field offset: 0x0
	public static readonly int unity_LightmapST; //Field offset: 0x4
	public static readonly int unity_ObjectToWorld; //Field offset: 0x8
	public static readonly int unity_WorldToObject; //Field offset: 0xC
	public static readonly int unity_MatrixPreviousM; //Field offset: 0x10
	public static readonly int unity_MatrixPreviousMI; //Field offset: 0x14
	public static readonly int unity_WorldBoundingSphere; //Field offset: 0x18
	public static readonly int unity_RendererUserValuesPropertyEntry; //Field offset: 0x1C
	public static readonly int[] DOTS_ST_WindParams; //Field offset: 0x20
	public static readonly int[] DOTS_ST_WindHistoryParams; //Field offset: 0x28

	private static DefaultShaderPropertyID() { }

}

