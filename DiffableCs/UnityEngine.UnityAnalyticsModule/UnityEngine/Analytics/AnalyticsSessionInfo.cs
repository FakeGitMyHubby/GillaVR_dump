namespace UnityEngine.Analytics;

[NativeHeader("UnityAnalyticsScriptingClasses.h")]
[NativeHeader("Modules/UnityAnalytics/Public/UnityAnalytics.h")]
[RequiredByNativeCode]
public static class AnalyticsSessionInfo
{
	public delegate SessionStateChanged
	{

		public SessionStateChanged(object object, nint method) { }

		public virtual void Invoke(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

	}

	[RequiredByNativeCode]
	internal enum Tag : int
	{
		kUnknown = null,
		kIntVal = null,
		kInt64Val = null,
		kUInt64Val = null,
		kDoubleVal = null,
		kBoolVal = null,
		kStringVal = null,
		kArrayVal = null,
		kMixedArrayVal = null,
		kMapVal = null,
		kMaxTags = null,
	}

	[CompilerGenerated]
	private static SessionStateChanged sessionStateChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static IdentityTokenChanged identityTokenChanged; //Field offset: 0x8

	[RequiredByNativeCode]
	internal static void CallIdentityTokenChanged(string token) { }

	[RequiredByNativeCode]
	internal static void CallSessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

}

