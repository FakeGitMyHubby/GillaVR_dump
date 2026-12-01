namespace UnityEngine;

public sealed class LightmapSettings : Object
{

	public static LightmapData[] lightmaps
	{
		 get { } //Length: 40
	}

	public static LightProbes lightProbes
	{
		 get { } //Length: 96
	}

	public static LightmapData[] get_lightmaps() { }

	public static LightProbes get_lightProbes() { }

	private static nint get_lightProbes_Injected() { }

}

