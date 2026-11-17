namespace Fusion;

[Extension]
public static class FusionPlayerLoopSystemUtils
{

	public static IDisposable AddToPlayerLoop(Type referenceSystemType, FusionPlayerLoopSystemAddMode addMode, Type ownerType, UpdateFunction updateDelegate) { }

	[Extension]
	public static FusionPlayerLoopSystemHandle AddToPlayerLoop(ref PlayerLoopSystem parentSystem, Type referenceSystemType, FusionPlayerLoopSystemAddMode addMode, Type ownerType, UpdateFunction updateDelegate) { }

	private static bool AddToPlayerLoopInternal(ref PlayerLoopSystem parentSystem, Type referenceSystemType, FusionPlayerLoopSystemAddMode addMode, Type ownerType, UpdateFunction updateDelegate) { }

	private static void InsertSystem(ref PlayerLoopSystem[] systems, int position, Type ownerType, UpdateFunction updateDelegate) { }

	public static bool RemoveFromPlayerLoop(Type type) { }

	[Extension]
	public static bool RemoveFromPlayerLoop(ref PlayerLoopSystem parentSystem, Type type) { }

}

