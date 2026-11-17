namespace UnityEngine.Rendering;

[AddComponentMenu(null)]
internal class DebugUpdater : MonoBehaviour
{

	public DebugUpdater() { }

	private static void DisableRuntime() { }

	private static void EnableRuntime() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void RuntimeInit() { }

	internal static void SetEnabled(bool enabled) { }

}

