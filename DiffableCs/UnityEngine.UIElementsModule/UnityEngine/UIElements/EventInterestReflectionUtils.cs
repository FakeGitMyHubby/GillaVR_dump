namespace UnityEngine.UIElements;

internal static class EventInterestReflectionUtils
{
	private static readonly Dictionary<Type, EventCategory> s_EventCategories; //Field offset: 0x0

	private static EventInterestReflectionUtils() { }

	private static int ComputeDefaultEventInterests(Type elementType, string methodName) { }

	internal static void GetDefaultEventInterests(Type elementType, out DefaultEventInterests categories) { }

	internal static EventCategory GetEventCategory(Type eventType) { }

}

