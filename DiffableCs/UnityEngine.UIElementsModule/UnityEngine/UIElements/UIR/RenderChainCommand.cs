namespace UnityEngine.UIElements.UIR;

internal class RenderChainCommand
{
	private static ProfilerMarker s_ImmediateOverheadMarker; //Field offset: 0x0
	public RenderData owner; //Field offset: 0x18
	public RenderChainCommand prev; //Field offset: 0x20
	public RenderChainCommand next; //Field offset: 0x28
	public CommandType type; //Field offset: 0x30
	public CommandFlags flags; //Field offset: 0x34
	public Material material; //Field offset: 0x38
	public MaterialPropertyBlock userProps; //Field offset: 0x40
	public TextureId texture; //Field offset: 0x48
	public int stencilRef; //Field offset: 0x4C
	public float sdfScale; //Field offset: 0x50
	public float sharpness; //Field offset: 0x54
	public MeshHandle mesh; //Field offset: 0x58
	public int indexOffset; //Field offset: 0x60
	public int indexCount; //Field offset: 0x64
	public Action callback; //Field offset: 0x68

	private static RenderChainCommand() { }

	public RenderChainCommand() { }

	private static Rect CombineScissorRects(Rect r0, Rect r1) { }

	public void ExecuteNonDrawMesh(DrawParams drawParams, float pixelsPerPoint, ref Exception immediateException) { }

	public static void PopScissor(DrawParams drawParams, float pixelsPerPoint) { }

	public static void PushScissor(DrawParams drawParams, Rect scissor, float pixelsPerPoint) { }

	private static RectInt RectPointsToPixelsAndFlipYAxis(Rect rect, Vector2 boundsMin, float pixelsPerPoint) { }

	public void Reset() { }

}

