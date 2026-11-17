namespace UnityEngine.Rendering;

[NativeHeader("Editor/Src/Graphics/ShaderCompilerData.h")]
[UsedByNativeCode]
public struct ShaderKeywordSet
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(GPUDrivenProcessor obj) { }

	}

	private nint m_KeywordState; //Field offset: 0x0
	private nint m_Shader; //Field offset: 0x8
	private nint m_ComputeShader; //Field offset: 0x10
	private ulong m_StateIndex; //Field offset: 0x18

	private void CheckKeywordCompatible(ShaderKeyword keyword) { }

	[FreeFunction("keywords::GetEnabledKeywords")]
	private static ShaderKeyword[] GetEnabledKeywords(ShaderKeywordSet state) { }

	private static ShaderKeyword[] GetEnabledKeywords_Injected(in ShaderKeywordSet state) { }

	public bool IsEnabled(ShaderKeyword keyword) { }

	[FreeFunction("keywords::IsKeywordEnabled")]
	private static bool IsKeywordNameEnabled(ShaderKeywordSet state, string name) { }

	private static bool IsKeywordNameEnabled_Injected(in ShaderKeywordSet state, ref ManagedSpanWrapper name) { }

	private static int ShaderKeywordComparer(ShaderKeyword kw1, ShaderKeyword kw2) { }

	public override string ToString() { }

}

