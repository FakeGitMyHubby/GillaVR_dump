namespace Liv.Lck;

public class LCKPluginManager : MonoBehaviour
{
	private ILckService _lckService; //Field offset: 0x20
	private bool autoInitializePlugins; //Field offset: 0x28
	private bool logPluginInfo; //Field offset: 0x29

	public LCKPluginManager() { }

	private void OnDestroy() { }

	private void Start() { }

	public void TestPluginAccess() { }

}

