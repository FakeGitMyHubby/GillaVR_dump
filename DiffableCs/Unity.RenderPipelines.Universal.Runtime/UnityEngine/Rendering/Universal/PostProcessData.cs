namespace UnityEngine.Rendering.Universal;

public class PostProcessData : ScriptableObject
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	public sealed class ShaderResources : KeyValuePair<char, __Canon>, T
	{
		public Shader stopNanPS; //Field offset: 0x10
		public Shader subpixelMorphologicalAntialiasingPS; //Field offset: 0x18
		public Shader gaussianDepthOfFieldPS; //Field offset: 0x20
		public Shader bokehDepthOfFieldPS; //Field offset: 0x28
		public Shader cameraMotionBlurPS; //Field offset: 0x30
		public Shader paniniProjectionPS; //Field offset: 0x38
		public Shader lutBuilderLdrPS; //Field offset: 0x40
		public Shader lutBuilderHdrPS; //Field offset: 0x48
		public Shader bloomPS; //Field offset: 0x50
		public Shader temporalAntialiasingPS; //Field offset: 0x58
		public Shader LensFlareDataDrivenPS; //Field offset: 0x60
		public Shader LensFlareScreenSpacePS; //Field offset: 0x68
		public Shader scalingSetupPS; //Field offset: 0x70
		public Shader easuPS; //Field offset: 0x78
		public Shader uberPostPS; //Field offset: 0x80
		public Shader finalPostPassPS; //Field offset: 0x88
		private int m_ShaderResourcesVersion; //Field offset: 0x90

		public bool isAvailableInPlayerBuild
		{
			 get { } //Length: 8
		}

		public int version
		{
			 get { } //Length: 8
		}

		public ShaderResources() { }

		public bool get_isAvailableInPlayerBuild() { }

		public int get_version() { }

	}

	public ShaderResources shaders; //Field offset: 0x18
	public TextureResources textures; //Field offset: 0x20

	public PostProcessData() { }

}

