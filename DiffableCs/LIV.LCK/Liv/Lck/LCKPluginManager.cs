namespace Liv.Lck;

public class LCKPluginManager : MonoBehaviour
{
	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[Header("Plugin Management")]
	[SerializeField]
	private bool autoInitializePlugins; //Field offset: 0x28
	[SerializeField]
	private bool logPluginInfo; //Field offset: 0x29

	public LCKPluginManager() { }

	private void OnDestroy() { }

	private void Start() { }

	[ContextMenu("Test Plugin Access")]
	public void TestPluginAccess() { }

}

