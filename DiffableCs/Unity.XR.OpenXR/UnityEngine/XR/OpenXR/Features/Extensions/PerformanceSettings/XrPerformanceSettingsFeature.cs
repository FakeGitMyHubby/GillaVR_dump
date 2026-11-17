namespace UnityEngine.XR.OpenXR.Features.Extensions.PerformanceSettings;

public class XrPerformanceSettingsFeature : OpenXRFeature
{
	internal delegate XrPerformanceNotificationDelegate
	{

		public XrPerformanceNotificationDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(PerformanceChangeNotification notification, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(PerformanceChangeNotification notification) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string extensionString = null; //Field offset: 0x0
	[CompilerGenerated]
	private static UnityAction<PerformanceChangeNotification> OnXrPerformanceChangeNotification; //Field offset: 0x0

	public static event UnityAction<PerformanceChangeNotification> OnXrPerformanceChangeNotification
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public XrPerformanceSettingsFeature() { }

	[CompilerGenerated]
	public static void add_OnXrPerformanceChangeNotification(UnityAction<PerformanceChangeNotification> value) { }

	protected internal override bool OnInstanceCreate(ulong xrInstance) { }

	[MonoPInvokeCallback(typeof(XrPerformanceNotificationDelegate))]
	private static void OnXrPerformanceNotificationCallback(PerformanceChangeNotification notification) { }

	[CompilerGenerated]
	public static void remove_OnXrPerformanceChangeNotification(UnityAction<PerformanceChangeNotification> value) { }

	public static bool SetPerformanceLevelHint(PerformanceDomain domain, PerformanceLevelHint level) { }

}

