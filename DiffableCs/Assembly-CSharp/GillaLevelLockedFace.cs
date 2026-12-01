//Type is in global namespace

public class GillaLevelLockedFace : MonoBehaviour
{
	public int level; //Field offset: 0x20
	public Material locked; //Field offset: 0x28
	public Material open; //Field offset: 0x30
	public Renderer[] renderers; //Field offset: 0x38

	public GillaLevelLockedFace() { }

	private void Apply() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

