namespace UnityEngine.InputSystem.Utilities;

internal static class DelegateHelpers
{

	public static void InvokeCallbacksSafe(ref CallbackArray<Action> callbacks, ProfilerMarker marker, string callbackName, object context = null) { }

	public static void InvokeCallbacksSafe(ref CallbackArray<Action<TValue>> callbacks, TValue argument, string callbackName, object context = null) { }

	public static void InvokeCallbacksSafe(ref CallbackArray<Action<TDelegate, TValue>> callbacks, TDelegate argument1, TValue argument2, ProfilerMarker marker, string callbackName, object context = null) { }

	public static void InvokeCallbacksSafe_AndInvokeReturnedActions(ref CallbackArray<Func<TValue1, Action>> callbacks, TValue1 argument, string callbackName, object context = null) { }

	public static bool InvokeCallbacksSafe_AnyCallbackReturnsObject(ref CallbackArray<Func<TValue2, TValue>> callbacks, TValue2 argument, string callbackName, object context = null) { }

	public static bool InvokeCallbacksSafe_AnyCallbackReturnsTrue(ref CallbackArray<Func<TValue1, TValue2, bool>> callbacks, TValue1 argument1, TValue2 argument2, string callbackName, object context = null) { }

}

