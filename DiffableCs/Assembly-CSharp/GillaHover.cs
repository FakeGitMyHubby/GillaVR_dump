//Type is in global namespace

public class GillaHover : MonoBehaviour
{
	public float height; //Field offset: 0x20
	public float period; //Field offset: 0x24
	public float spin; //Field offset: 0x28
	public float sway; //Field offset: 0x2C
	public float swaySpeed; //Field offset: 0x30
	public Vector3 drift; //Field offset: 0x34
	private Vector3 rest; //Field offset: 0x40
	private Quaternion restTurn; //Field offset: 0x4C
	private float turned; //Field offset: 0x5C

	public GillaHover() { }

	private void Awake() { }

	private void Update() { }

}

