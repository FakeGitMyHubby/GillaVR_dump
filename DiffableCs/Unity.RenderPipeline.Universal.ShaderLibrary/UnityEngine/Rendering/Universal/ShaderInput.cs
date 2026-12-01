namespace UnityEngine.Rendering.Universal;

public static class ShaderInput
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	public struct ShadowData
	{
		public Matrix4x4 worldToShadowMatrix; //Field offset: 0x0
		public Vector4 shadowParams; //Field offset: 0x40

	}


}

