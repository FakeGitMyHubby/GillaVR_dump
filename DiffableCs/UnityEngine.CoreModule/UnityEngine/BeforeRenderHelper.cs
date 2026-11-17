namespace UnityEngine;

internal static class BeforeRenderHelper
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(RectOffset rectOffset) { }

	}

	private static List<OrderBlock> s_OrderBlocks; //Field offset: 0x0

	private static BeforeRenderHelper() { }

	private static int GetUpdateOrder(UnityAction callback) { }

	public static void Invoke() { }

	public static void RegisterCallback(UnityAction callback) { }

	public static void UnregisterCallback(UnityAction callback) { }

}

