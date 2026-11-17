//Type is in global namespace

public class GillaHover : MonoBehaviour
{
	[Tooltip("How far it goes up and down from where it was put, metres.")]
	public float height; //Field offset: 0x20
	[Tooltip("Seconds for one bob up and down.")]
	public float period; //Field offset: 0x24
	[Tooltip("Degrees a second it turns about its up as it floats (0: it doesn't).")]
	public float spin; //Field offset: 0x28
	[Tooltip("Degrees it swings to and fro about its forward, as a hung tag (0: it doesn't), and how fast (radians a second).")]
	public float sway; //Field offset: 0x2C
	[Tooltip("Degrees it swings to and fro about its forward, as a hung tag (0: it doesn't), and how fast (radians a second).")]
	public float swaySpeed; //Field offset: 0x30
	[Tooltip("A slow drift as it floats (Animal Company's bundle animals): degrees it rocks about its X, Y and Z, each at its own pace.")]
	public Vector3 drift; //Field offset: 0x34
	private Vector3 rest; //Field offset: 0x40
	private Quaternion restTurn; //Field offset: 0x4C
	private float turned; //Field offset: 0x5C

	public GillaHover() { }

	private void Awake() { }

	private void Update() { }

}

