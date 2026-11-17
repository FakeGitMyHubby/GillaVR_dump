namespace UnityEngine.Experimental.GlobalIllumination;

public static class Lightmapping
{
	[VisibleToOtherModules]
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

	[RequiredByNativeCode]
	private static readonly RequestLightsDelegate s_DefaultDelegate; //Field offset: 0x0
	[RequiredByNativeCode]
	private static RequestLightsDelegate s_RequestLightsDelegate; //Field offset: 0x8

	private static Lightmapping() { }

	[RequiredByNativeCode]
	public static RequestLightsDelegate GetDelegate() { }

	[RequiredByNativeCode]
	internal static void RequestLights(Light[] lights, nint outLightsPtr, int outLightsCount) { }

	[RequiredByNativeCode]
	public static void ResetDelegate() { }

	[RequiredByNativeCode]
	public static void SetDelegate(RequestLightsDelegate del) { }

}

