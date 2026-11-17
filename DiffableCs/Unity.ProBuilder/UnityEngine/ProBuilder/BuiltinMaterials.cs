namespace UnityEngine.ProBuilder;

public static class BuiltinMaterials
{
	private static bool s_IsInitialized; //Field offset: 0x0
	public const string dotShader = null; //Field offset: 0x0
	public const string wireShader = null; //Field offset: 0x0
	public const string pointShader = null; //Field offset: 0x0
	private const string k_SelectionPickerShader = null; //Field offset: 0x0
	public const string lineShader = null; //Field offset: 0x0
	public const string faceShader = null; //Field offset: 0x0
	public const string lineShaderMetal = null; //Field offset: 0x0
	internal static readonly Color previewColor; //Field offset: 0x4
	private static Shader s_SelectionPickerShader; //Field offset: 0x18
	private static bool s_GeometryShadersSupported; //Field offset: 0x20
	private static Material s_DefaultMaterial; //Field offset: 0x28
	private static Material s_FacePickerMaterial; //Field offset: 0x30
	private static Material s_VertexPickerMaterial; //Field offset: 0x38
	private static Material s_EdgePickerMaterial; //Field offset: 0x40
	private static Material s_UnityDefaultDiffuse; //Field offset: 0x48
	private static Material s_ShapePreviewMaterial; //Field offset: 0x50
	private static string k_EdgePickerShader; //Field offset: 0x58
	private static string k_VertexPickerShader; //Field offset: 0x60
	private static string k_FacePickerShader; //Field offset: 0x68
	private static string k_EdgePickerMaterial; //Field offset: 0x70
	private static string k_FacePickerMaterial; //Field offset: 0x78
	private static string k_VertexPickerMaterial; //Field offset: 0x80

	internal static Material colliderMaterial
	{
		 get { } //Length: 252
	}

	public static Material defaultMaterial
	{
		 get { } //Length: 220
	}

	internal static Material edgePickerMaterial
	{
		 get { } //Length: 92
	}

	internal static Material facePickerMaterial
	{
		 get { } //Length: 92
	}

	public static bool geometryShadersSupported
	{
		 get { } //Length: 92
	}

	internal static Shader selectionPickerShader
	{
		 get { } //Length: 92
	}

	internal static Material ShapePreviewMaterial
	{
		 get { } //Length: 220
	}

	internal static Material triggerMaterial
	{
		 get { } //Length: 252
	}

	internal static Material vertexPickerMaterial
	{
		 get { } //Length: 92
	}

	private static BuiltinMaterials() { }

	internal static Material get_colliderMaterial() { }

	public static Material get_defaultMaterial() { }

	internal static Material get_edgePickerMaterial() { }

	internal static Material get_facePickerMaterial() { }

	public static bool get_geometryShadersSupported() { }

	internal static Shader get_selectionPickerShader() { }

	internal static Material get_ShapePreviewMaterial() { }

	internal static Material get_triggerMaterial() { }

	internal static Material get_vertexPickerMaterial() { }

	internal static Material GetDefaultMaterial() { }

	internal static Material GetLegacyDiffuse() { }

	private static Material GetPreviewMaterial() { }

	private static void Init() { }

}

