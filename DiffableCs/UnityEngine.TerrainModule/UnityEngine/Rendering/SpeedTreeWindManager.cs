namespace UnityEngine.Rendering;

internal static class SpeedTreeWindManager
{

	public static void UpdateWindAndWriteBufferWindParams(ReadOnlySpan<EntityId> renderersID, SpeedTreeWindParamsBufferIterator windParams, bool history) { }

	private static void UpdateWindAndWriteBufferWindParams_Injected(ref ManagedSpanWrapper renderersID, in SpeedTreeWindParamsBufferIterator windParams, bool history) { }

}

