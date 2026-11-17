namespace UnityEngine;

[NativeClass("UI::CanvasRenderer")]
[NativeHeader("Modules/UI/CanvasRenderer.h")]
[UIModuleHelpURL("class-CanvasRenderer")]
public sealed class CanvasRenderer : Component
{

	public int absoluteDepth
	{
		 get { } //Length: 120
	}

	public Vector2 clippingSoftness
	{
		 set { } //Length: 132
	}

	[NativeProperty("ShouldCull", False, 0)]
	public bool cull
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool cullTransparentMesh
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool hasMoved
	{
		 get { } //Length: 120
	}

	public bool hasPopInstruction
	{
		 set { } //Length: 128
	}

	public int materialCount
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int popMaterialCount
	{
		 set { } //Length: 128
	}

	public CanvasRenderer() { }

	public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<Vector4> prevPositions) { }

	public void Clear() { }

	private static void Clear_Injected(nint _unity_self) { }

	public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<Vector4> prevPositions, List<int> indices) { }

	[StaticAccessor("UI", 2)]
	private static void CreateUIVertexStreamInternal(List<UIVertex> verts, ReadOnlySpan<Vector3> positions, ReadOnlySpan<Color32> colors, ReadOnlySpan<Vector4> uv0S, ReadOnlySpan<Vector4> uv1S, ReadOnlySpan<Vector4> uv2S, ReadOnlySpan<Vector4> uv3S, ReadOnlySpan<Vector3> normals, ReadOnlySpan<Vector4> tangents, ReadOnlySpan<Vector4> prevPositions, ReadOnlySpan<int> indices) { }

	private static void CreateUIVertexStreamInternal_Injected(ref BlittableListWrapper verts, ref ManagedSpanWrapper positions, ref ManagedSpanWrapper colors, ref ManagedSpanWrapper uv0S, ref ManagedSpanWrapper uv1S, ref ManagedSpanWrapper uv2S, ref ManagedSpanWrapper uv3S, ref ManagedSpanWrapper normals, ref ManagedSpanWrapper tangents, ref ManagedSpanWrapper prevPositions, ref ManagedSpanWrapper indices) { }

	public void DisableRectClipping() { }

	private static void DisableRectClipping_Injected(nint _unity_self) { }

	public void EnableRectClipping(Rect rect) { }

	private static void EnableRectClipping_Injected(nint _unity_self, in Rect rect) { }

	public int get_absoluteDepth() { }

	private static int get_absoluteDepth_Injected(nint _unity_self) { }

	public bool get_cull() { }

	private static bool get_cull_Injected(nint _unity_self) { }

	public bool get_cullTransparentMesh() { }

	private static bool get_cullTransparentMesh_Injected(nint _unity_self) { }

	public bool get_hasMoved() { }

	private static bool get_hasMoved_Injected(nint _unity_self) { }

	public int get_materialCount() { }

	private static int get_materialCount_Injected(nint _unity_self) { }

	public Color GetColor() { }

	private static void GetColor_Injected(nint _unity_self, out Color ret) { }

	public Material GetMaterial(int index) { }

	public Material GetMaterial() { }

	private static nint GetMaterial_Injected(nint _unity_self, int index) { }

	public void set_clippingSoftness(Vector2 value) { }

	private static void set_clippingSoftness_Injected(nint _unity_self, in Vector2 value) { }

	public void set_cull(bool value) { }

	private static void set_cull_Injected(nint _unity_self, bool value) { }

	public void set_cullTransparentMesh(bool value) { }

	private static void set_cullTransparentMesh_Injected(nint _unity_self, bool value) { }

	public void set_hasPopInstruction(bool value) { }

	private static void set_hasPopInstruction_Injected(nint _unity_self, bool value) { }

	public void set_materialCount(int value) { }

	private static void set_materialCount_Injected(nint _unity_self, int value) { }

	public void set_popMaterialCount(int value) { }

	private static void set_popMaterialCount_Injected(nint _unity_self, int value) { }

	public void SetAlphaTexture(Texture texture) { }

	private static void SetAlphaTexture_Injected(nint _unity_self, nint texture) { }

	public void SetColor(Color color) { }

	private static void SetColor_Injected(nint _unity_self, in Color color) { }

	public void SetMaterial(Material material, Texture texture) { }

	public void SetMaterial(Material material, int index) { }

	private static void SetMaterial_Injected(nint _unity_self, nint material, int index) { }

	public void SetMesh(Mesh mesh) { }

	private static void SetMesh_Injected(nint _unity_self, nint mesh) { }

	public void SetPopMaterial(Material material, int index) { }

	private static void SetPopMaterial_Injected(nint _unity_self, nint material, int index) { }

	public void SetSecondaryTexture(int index, string name, Texture2D texture) { }

	private static void SetSecondaryTexture_Injected(nint _unity_self, int index, ref ManagedSpanWrapper name, nint texture) { }

	public void SetSecondaryTextureCount(int size) { }

	private static void SetSecondaryTextureCount_Injected(nint _unity_self, int size) { }

	public void SetTexture(Texture texture) { }

	private static void SetTexture_Injected(nint _unity_self, nint texture) { }

	private static void SplitIndicesStreamsInternal(List<UIVertex> verts, List<int> indices) { }

	public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<Vector4> prevPositions, List<int> indices) { }

	[StaticAccessor("UI", 2)]
	private static void SplitUIVertexStreamsInternal(ReadOnlySpan<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<Vector4> prevPositions) { }

	private static void SplitUIVertexStreamsInternal_Injected(ref ManagedSpanWrapper verts, ref BlittableListWrapper positions, ref BlittableListWrapper colors, ref BlittableListWrapper uv0S, ref BlittableListWrapper uv1S, ref BlittableListWrapper uv2S, ref BlittableListWrapper uv3S, ref BlittableListWrapper normals, ref BlittableListWrapper tangents, ref BlittableListWrapper prevPositions) { }

}

