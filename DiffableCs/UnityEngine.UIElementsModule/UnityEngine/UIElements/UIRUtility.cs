namespace UnityEngine.UIElements;

[Extension]
internal static class UIRUtility
{
	[ThreadStatic]
	private static Nullable<int> s_ThreadIndex; //Field offset: 0x80000000
	private static readonly ProfilerMarker k_ComputeTransformMatrixMarker; //Field offset: 0x0
	public static readonly string k_DefaultShaderName; //Field offset: 0x8

	private static UIRUtility() { }

	public static Rect CastToRect(RectInt rect) { }

	public static RectInt CastToRectInt(Rect rect) { }

	private static void ComputeMatrixRelativeToAncestor(RenderData renderData, RenderData ancestor, out Matrix4x4 transform) { }

	public static void ComputeMatrixRelativeToRenderTree(RenderData renderData, out Matrix4x4 transform) { }

	internal static void ComputeTransformMatrix(RenderData renderData, RenderData ancestor, out Matrix4x4 result) { }

	public static void Destroy(Object obj) { }

	public static Rect Encapsulate(Rect a, Rect b) { }

	public static int GetNextPow2(int n) { }

	public static int GetNextPow2Exp(int n) { }

	public static int GetPrevPow2(int n) { }

	public static int GetThreadIndex() { }

	public static void GetVerticesTransformInfo(RenderData renderData, out Matrix4x4 transform) { }

	public static Rect InflateByMargins(Rect r, PostProcessingMargins margins) { }

	public static bool IsRoundRect(VisualElement ve) { }

	public static bool IsVectorImageBackground(VisualElement ve) { }

	public static bool RectHasArea(RectInt rect) { }

	public static bool RectHasArea(Rect rect) { }

	public static bool ShapeWindingIsClockwise(int maskDepth, int stencilRef) { }

}

