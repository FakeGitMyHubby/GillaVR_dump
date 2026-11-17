namespace UnityEngine.InputSystem.Utilities;

internal static class DelegateHelpers
{

	public static void InvokeCallbacksSafe(ref CallbackArray<Action> callbacks, ProfilerMarker marker, string callbackName, object context = null) { }

	public static void InvokeCallbacksSafe(ref CallbackArray<Action<TValue>> callbacks, TValue argument, string callbackName, object context = null) { }

	public static void InvokeCallbacksSafe(ref CallbackArray<Action<TValue1, TValue2>> callbacks, TValue1 argument1, TValue2 argument2, ProfilerMarker marker, string callbackName, object context = null) { }

	public static void InvokeCallbacksSafe_AndInvokeReturnedActions(ref CallbackArray<Func<TValue, Action>> callbacks, TValue argument, string callbackName, object context = null) { }

	public static bool InvokeCallbacksSafe_AnyCallbackReturnsObject(ref CallbackArray<Func<TValue, TReturn>> callbacks, TValue argument, string callbackName, object context = null) { }

	public static bool InvokeCallbacksSafe_AnyCallbackReturnsTrue(ref CallbackArray<Func<TValue1, TValue2, bool>> callbacks, TValue1 argument1, TValue2 argument2, string callbackName, object context = null) { }

}

