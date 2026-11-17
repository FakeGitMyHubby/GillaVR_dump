namespace UnityEngine.XR.OpenXR.Features;

public class ApiLayersFeature : OpenXRFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ApiLayer, string> <>9__10_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetEnabledApiLayers>b__10_1(ApiLayer layer) { }

	}

	public enum StatusCode : int
	{
		PlatformQualifiedSuccess = null,
		UnqualifiedSuccess = null,
		PlatformError = null,
		UnknownError = null,
		ProviderUninitialized = null,
		ProviderNotStarted = null,
		ValidationFailure = null,
		Unsupported = null,
	}

	public const string featureId = null; //Field offset: 0x0
	private static List<ISupport> s_ApiLayersSupport; //Field offset: 0x0
	[SerializeField]
	private ApiLayers m_ApiLayers; //Field offset: 0x70

	public ApiLayers apiLayers
	{
		 get { } //Length: 8
	}

	private static ApiLayersFeature() { }

	public ApiLayersFeature() { }

	public static void AddSupport(ISupport support) { }

	public ApiLayers get_apiLayers() { }

	private string[] GetEnabledApiLayers() { }

	protected internal override nint HookGetInstanceProcAddr(nint hookGetInstanceProcAddr) { }

	protected internal override bool OnInstanceCreate(ulong xrInstance) { }

	protected internal override void OnInstanceDestroy(ulong xrInstance) { }

	public static void RemoveSupport(ISupport support) { }

	private static void SetEnabledApiLayers(string[] apiLayerNames, int arraySize) { }

}

