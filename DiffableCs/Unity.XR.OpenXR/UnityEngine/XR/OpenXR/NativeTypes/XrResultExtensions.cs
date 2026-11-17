namespace UnityEngine.XR.OpenXR.NativeTypes;

[Extension]
public static class XrResultExtensions
{

	[Extension]
	public static bool IsError(XrResult xrResult) { }

	[Extension]
	public static bool IsSuccess(XrResult xrResult) { }

	[Extension]
	public static bool IsUnqualifiedSuccess(XrResult xrResult) { }

}

