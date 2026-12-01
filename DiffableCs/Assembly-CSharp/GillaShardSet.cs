//Type is in global namespace

public class GillaShardSet : MonoBehaviour
{
	public readonly List<Material> own; //Field offset: 0x20
	public readonly List<Texture2D> furs; //Field offset: 0x28
	public int alive; //Field offset: 0x30

	public GillaShardSet() { }

	public void Gone() { }

	private void OnDestroy() { }

}

