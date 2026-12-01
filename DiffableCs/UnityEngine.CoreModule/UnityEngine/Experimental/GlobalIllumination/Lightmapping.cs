namespace UnityEngine.Experimental.GlobalIllumination;

public static class Lightmapping
{
	internal delegate CreateOutputMethod
	{

		public CreateOutputMethod(object object, nint method) { }

		public virtual PlayableOutput Invoke(PlayableGraph graph, string name) { }

	}

	public delegate RequestLightsDelegate
	{

		public RequestLightsDelegate(object object, nint method) { }

		public virtual void Invoke(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }

	}

	private static readonly RequestLightsDelegate s_DefaultDelegate; //Field offset: 0x0
	private static RequestLightsDelegate s_RequestLightsDelegate; //Field offset: 0x8

	private static Lightmapping() { }

	public static RequestLightsDelegate GetDelegate() { }

	internal static void RequestLights(Light[] lights, nint outLightsPtr, int outLightsCount) { }

	public static void ResetDelegate() { }

	public static void SetDelegate(RequestLightsDelegate del) { }

}

