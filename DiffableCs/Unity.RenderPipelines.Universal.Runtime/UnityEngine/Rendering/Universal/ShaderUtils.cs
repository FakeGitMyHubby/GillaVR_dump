namespace UnityEngine.Rendering.Universal;

public static class ShaderUtils
{
	internal enum Version : int
	{
		Initial = null,
	}

	private static readonly string[] s_ShaderPaths; //Field offset: 0x0

	internal static float PersistentDeltaTime
	{
		 get { } //Length: 8
	}

	private static ShaderUtils() { }

	internal static float get_PersistentDeltaTime() { }

	public static ShaderPathID GetEnumFromPath(string path) { }

	public static string GetShaderPath(ShaderPathID id) { }

	public static bool IsLWShader(Shader shader) { }

}

