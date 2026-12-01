namespace UnityEngine;

public sealed class Shader : Object
{

	public static string globalRenderPipeline
	{
		 get { } //Length: 244
		 set { } //Length: 464
	}

	public bool isSupported
	{
		 get { } //Length: 120
	}

	public LocalKeywordSpace keywordSpace
	{
		 get { } //Length: 136
	}

	public int passCount
	{
		 get { } //Length: 120
	}

	private Shader() { }

	public static void DisableKeyword(string keyword) { }

	private static void DisableKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	public static void EnableKeyword(string keyword) { }

	private static void EnableKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	public static Shader Find(string name) { }

	public static string get_globalRenderPipeline() { }

	private static void get_globalRenderPipeline_Injected(out ManagedSpanWrapper ret) { }

	public bool get_isSupported() { }

	private static bool get_isSupported_Injected(nint _unity_self) { }

	public LocalKeywordSpace get_keywordSpace() { }

	private static void get_keywordSpace_Injected(nint _unity_self, out LocalKeywordSpace ret) { }

	public int get_passCount() { }

	private static int get_passCount_Injected(nint _unity_self) { }

	public static int PropertyToID(string name) { }

	private static int PropertyToID_Injected(ref ManagedSpanWrapper name) { }

	public static void set_globalRenderPipeline(string value) { }

	private static void set_globalRenderPipeline_Injected(ref ManagedSpanWrapper value) { }

	public static void SetGlobalColor(int nameID, Color value) { }

	public static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	private static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	private static void SetGlobalConstantBufferImpl_Injected(int name, nint value, int offset, int size) { }

	public static void SetGlobalFloat(int nameID, float value) { }

	public static void SetGlobalFloatArray(int nameID, float[] values) { }

	private static void SetGlobalFloatArray(int name, float[] values, int count) { }

	private static void SetGlobalFloatArrayImpl(int name, float[] values, int count) { }

	private static void SetGlobalFloatArrayImpl_Injected(int name, ref ManagedSpanWrapper values, int count) { }

	private static void SetGlobalFloatImpl(int name, float value) { }

	public static void SetGlobalTexture(int nameID, Texture value) { }

	private static void SetGlobalTextureImpl(int name, Texture value) { }

	private static void SetGlobalTextureImpl_Injected(int name, nint value) { }

	public static void SetGlobalVector(int nameID, Vector4 value) { }

	private static void SetGlobalVectorImpl(int name, Vector4 value) { }

	private static void SetGlobalVectorImpl_Injected(int name, in Vector4 value) { }

	internal static int TagToID(string name) { }

	private static int TagToID_Injected(ref ManagedSpanWrapper name) { }

	public static bool TryConvertPropertyIDToName(int propertyID, out string name) { }

	private static bool TryConvertPropertyIDToName_Injected(int propertyID, out ManagedSpanWrapper name) { }

}

