namespace UnityEngine;

[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ShaderNameRegistry.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Misc/ResourceManager.h")]
[NativeHeader("Runtime/Shaders/Shader.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/GpuPrograms/ShaderVariantCollection.h")]
public sealed class Shader : Object
{

	public static string globalRenderPipeline
	{
		 get { } //Length: 244
		 set { } //Length: 464
	}

	public bool isSupported
	{
		[NativeMethod("IsSupported")]
		 get { } //Length: 120
	}

	public LocalKeywordSpace keywordSpace
	{
		 get { } //Length: 136
	}

	public int passCount
	{
		[FreeFunction(Name = "ShaderScripting::GetPassCount", HasExplicitThis = True)]
		 get { } //Length: 120
	}

	private Shader() { }

	[FreeFunction("ShaderScripting::DisableKeyword")]
	public static void DisableKeyword(string keyword) { }

	private static void DisableKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	[FreeFunction("ShaderScripting::EnableKeyword")]
	public static void EnableKeyword(string keyword) { }

	private static void EnableKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	public static Shader Find(string name) { }

	public static string get_globalRenderPipeline() { }

	private static void get_globalRenderPipeline_Injected(out ManagedSpanWrapper ret) { }

	[NativeMethod("IsSupported")]
	public bool get_isSupported() { }

	private static bool get_isSupported_Injected(nint _unity_self) { }

	public LocalKeywordSpace get_keywordSpace() { }

	private static void get_keywordSpace_Injected(nint _unity_self, out LocalKeywordSpace ret) { }

	[FreeFunction(Name = "ShaderScripting::GetPassCount", HasExplicitThis = True)]
	public int get_passCount() { }

	private static int get_passCount_Injected(nint _unity_self) { }

	[FreeFunction(Name = "ShaderScripting::PropertyToID", IsThreadSafe = True)]
	public static int PropertyToID(string name) { }

	private static int PropertyToID_Injected(ref ManagedSpanWrapper name) { }

	public static void set_globalRenderPipeline(string value) { }

	private static void set_globalRenderPipeline_Injected(ref ManagedSpanWrapper value) { }

	public static void SetGlobalColor(int nameID, Color value) { }

	public static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	[FreeFunction("ShaderScripting::SetGlobalConstantBuffer")]
	private static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	private static void SetGlobalConstantBufferImpl_Injected(int name, nint value, int offset, int size) { }

	public static void SetGlobalFloat(int nameID, float value) { }

	public static void SetGlobalFloatArray(int nameID, float[] values) { }

	private static void SetGlobalFloatArray(int name, float[] values, int count) { }

	[FreeFunction("ShaderScripting::SetGlobalFloatArray")]
	private static void SetGlobalFloatArrayImpl(int name, float[] values, int count) { }

	private static void SetGlobalFloatArrayImpl_Injected(int name, ref ManagedSpanWrapper values, int count) { }

	[FreeFunction("ShaderScripting::SetGlobalFloat")]
	private static void SetGlobalFloatImpl(int name, float value) { }

	public static void SetGlobalTexture(int nameID, Texture value) { }

	[FreeFunction("ShaderScripting::SetGlobalTexture")]
	private static void SetGlobalTextureImpl(int name, Texture value) { }

	private static void SetGlobalTextureImpl_Injected(int name, nint value) { }

	public static void SetGlobalVector(int nameID, Vector4 value) { }

	[FreeFunction("ShaderScripting::SetGlobalVector")]
	private static void SetGlobalVectorImpl(int name, Vector4 value) { }

	private static void SetGlobalVectorImpl_Injected(int name, in Vector4 value) { }

	[FreeFunction("ShaderScripting::TagToID")]
	internal static int TagToID(string name) { }

	private static int TagToID_Injected(ref ManagedSpanWrapper name) { }

	[FreeFunction(Name = "ShaderScripting::PropertyIDToName", IsThreadSafe = True)]
	public static bool TryConvertPropertyIDToName(int propertyID, out string name) { }

	private static bool TryConvertPropertyIDToName_Injected(int propertyID, out ManagedSpanWrapper name) { }

}

