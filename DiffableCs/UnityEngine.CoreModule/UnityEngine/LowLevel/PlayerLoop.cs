namespace UnityEngine.LowLevel;

public class PlayerLoop
{

	public static PlayerLoopSystem GetCurrentPlayerLoop() { }

	private static PlayerLoopSystemInternal[] GetCurrentPlayerLoopInternal() { }

	private static PlayerLoopSystem InternalToPlayerLoopSystem(PlayerLoopSystemInternal[] internalSys, ref int offset) { }

	private static int PlayerLoopSystemToInternal(PlayerLoopSystem sys, ref List<PlayerLoopSystemInternal> internalSys) { }

	public static void SetPlayerLoop(PlayerLoopSystem loop) { }

	private static void SetPlayerLoopInternal(PlayerLoopSystemInternal[] loop) { }

}

