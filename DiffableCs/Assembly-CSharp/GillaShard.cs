//Type is in global namespace

public class GillaShard : MonoBehaviour
{
	public Mesh mesh; //Field offset: 0x20
	public GillaShardSet set; //Field offset: 0x28
	public Vector3 thrown; //Field offset: 0x30
	public int madeFrame; //Field offset: 0x3C

	public GillaShard() { }

	private void OnDestroy() { }

}

