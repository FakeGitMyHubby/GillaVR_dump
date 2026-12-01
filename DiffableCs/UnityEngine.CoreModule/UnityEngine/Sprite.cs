namespace UnityEngine;

public sealed class Sprite : Object
{

	public Texture2D associatedAlphaSplitTexture
	{
		 get { } //Length: 148
	}

	public Vector4 border
	{
		 get { } //Length: 148
	}

	public Bounds bounds
	{
		 get { } //Length: 164
	}

	public bool packed
	{
		 get { } //Length: 24
	}

	public SpritePackingRotation packingRotation
	{
		 get { } //Length: 4
	}

	public Vector2 pivot
	{
		 get { } //Length: 136
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 120
	}

	public Rect rect
	{
		 get { } //Length: 148
	}

	public Texture2D texture
	{
		 get { } //Length: 148
	}

	public ushort[] triangles
	{
		 get { } //Length: 120
	}

	public Vector2[] uv
	{
		 get { } //Length: 120
	}

	public Vector2[] vertices
	{
		 get { } //Length: 120
	}

	private Sprite() { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTextures) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType) { }

	internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	private static Sprite CreateSpriteInternal(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	private static nint CreateSpriteInternal_Injected(nint texture, in Rect rect, in Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, in Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	public Texture2D get_associatedAlphaSplitTexture() { }

	private static nint get_associatedAlphaSplitTexture_Injected(nint _unity_self) { }

	public Vector4 get_border() { }

	private static void get_border_Injected(nint _unity_self, out Vector4 ret) { }

	public Bounds get_bounds() { }

	private static void get_bounds_Injected(nint _unity_self, out Bounds ret) { }

	public bool get_packed() { }

	public SpritePackingRotation get_packingRotation() { }

	public Vector2 get_pivot() { }

	private static void get_pivot_Injected(nint _unity_self, out Vector2 ret) { }

	public float get_pixelsPerUnit() { }

	private static float get_pixelsPerUnit_Injected(nint _unity_self) { }

	public Rect get_rect() { }

	private static void get_rect_Injected(nint _unity_self, out Rect ret) { }

	public Texture2D get_texture() { }

	private static nint get_texture_Injected(nint _unity_self) { }

	public ushort[] get_triangles() { }

	private static ushort[] get_triangles_Injected(nint _unity_self) { }

	public Vector2[] get_uv() { }

	private static Vector2[] get_uv_Injected(nint _unity_self) { }

	public Vector2[] get_vertices() { }

	private static Vector2[] get_vertices_Injected(nint _unity_self) { }

	internal Vector4 GetInnerUVs() { }

	private static void GetInnerUVs_Injected(nint _unity_self, out Vector4 ret) { }

	internal Vector4 GetOuterUVs() { }

	private static void GetOuterUVs_Injected(nint _unity_self, out Vector4 ret) { }

	internal int GetPacked() { }

	private static int GetPacked_Injected(nint _unity_self) { }

	internal int GetPackingRotation() { }

	private static int GetPackingRotation_Injected(nint _unity_self) { }

	internal Vector4 GetPadding() { }

	private static void GetPadding_Injected(nint _unity_self, out Vector4 ret) { }

	public int GetSecondaryTextureCount() { }

	private static int GetSecondaryTextureCount_Injected(nint _unity_self) { }

	public int GetSecondaryTextures(out SecondarySpriteTexture[] secondaryTexture) { }

	private static int GetSecondaryTextures_Injected(nint _unity_self, out SecondarySpriteTexture[] secondaryTexture) { }

}

