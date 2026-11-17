namespace UnityEngine;

internal static class SubsystemDescriptorBindings
{

	public static nint Create(nint descriptorPtr) { }

	public static string GetId(nint descriptorPtr) { }

	private static void GetId_Injected(nint descriptorPtr, out ManagedSpanWrapper ret) { }

}

