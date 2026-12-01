namespace UnityEngine.Rendering;

public struct LocalKeyword : KeyValuePair<byte, __Canon>
{
	internal readonly LocalKeywordSpace m_SpaceInfo; //Field offset: 0x0
	internal readonly string m_Name; //Field offset: 0x8
	internal readonly uint m_Index; //Field offset: 0x10

	public LocalKeyword(Shader shader, string name) { }

	public LocalKeyword(ComputeShader shader, string name) { }

	public override bool Equals(object o) { }

	public bool Equals(LocalKeyword rhs) { }

	private static uint GetComputeShaderKeywordCount(ComputeShader shader) { }

	private static uint GetComputeShaderKeywordCount_Injected(nint shader) { }

	private static uint GetComputeShaderKeywordIndex(ComputeShader shader, string keyword) { }

	private static uint GetComputeShaderKeywordIndex_Injected(nint shader, ref ManagedSpanWrapper keyword) { }

	public override int GetHashCode() { }

	private static uint GetShaderKeywordCount(Shader shader) { }

	private static uint GetShaderKeywordCount_Injected(nint shader) { }

	private static uint GetShaderKeywordIndex(Shader shader, string keyword) { }

	private static uint GetShaderKeywordIndex_Injected(nint shader, ref ManagedSpanWrapper keyword) { }

	public override string ToString() { }

}

