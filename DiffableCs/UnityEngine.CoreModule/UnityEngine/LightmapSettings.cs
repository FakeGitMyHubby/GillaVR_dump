namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LightmapSettings.h")]
[StaticAccessor("GetLightmapSettings()")]
public sealed class LightmapSettings : Object
{

	public static LightmapData[] lightmaps
	{
		[FreeFunction]
		 get { } //Length: 40
	}

	public static LightProbes lightProbes
	{
		 get { } //Length: 96
	}

	[FreeFunction]
	public static LightmapData[] get_lightmaps() { }

	public static LightProbes get_lightProbes() { }

	private static nint get_lightProbes_Injected() { }

}

