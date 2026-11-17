namespace UnityEngine.Analytics;

[Flags]
public enum SendEventOptions : int
{
	kAppendNone = null,
	kAppendBuildGuid = null,
	kAppendBuildTarget = null,
}

