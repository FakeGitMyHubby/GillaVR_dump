namespace Liv.Lck;

internal static class LckUpdateManager
{
	private static ILckEarlyUpdate _earlyUpdateSystem; //Field offset: 0x0
	private static ILckLateUpdate _lateUpdateSystem; //Field offset: 0x8

	private static PlayerLoopSystem AddSystem(in PlayerLoopSystem loopSystem, PlayerLoopSystem systemToAdd) { }

	[RuntimeInitializeOnLoadMethod]
	private static void Init() { }

	private static void OnEarlyUpdate() { }

	private static void OnLateUpdate() { }

	public static void RegisterSingleEarlyUpdate(ILckEarlyUpdate earlyUpdateSystem) { }

	public static void RegisterSingleLateUpdate(ILckLateUpdate lateUpdateSystem) { }

	private static PlayerLoopSystem RemoveSystem(in PlayerLoopSystem loopSystem) { }

	public static void UnregisterSingleEarlyUpdate(ILckEarlyUpdate earlyUpdateSystem) { }

	public static void UnregisterSingleLateUpdate(ILckLateUpdate lateUpdateSystem) { }

}

