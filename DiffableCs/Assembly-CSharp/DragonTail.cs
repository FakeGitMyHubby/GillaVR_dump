//Type is in global namespace

[DefaultExecutionOrder(210)]
public class DragonTail : MonoBehaviour
{
	[Tooltip("Its segments, root to tip, each one the child of the one before.")]
	public Transform[] segments; //Field offset: 0x20
	[Tooltip("The swish: degrees at the tip, and swishes a second, standing still; going fast it's this much more.")]
	public float swish; //Field offset: 0x28
	[Tooltip("The swish: degrees at the tip, and swishes a second, standing still; going fast it's this much more.")]
	public float swishRate; //Field offset: 0x2C
	[Tooltip("The swish: degrees at the tip, and swishes a second, standing still; going fast it's this much more.")]
	public float fastBoost; //Field offset: 0x30
	[Tooltip("How much it drags behind as you move (degrees per m/s), and the most.")]
	public float drag; //Field offset: 0x34
	[Tooltip("How much it drags behind as you move (degrees per m/s), and the most.")]
	public float maxDrag; //Field offset: 0x38
	private Quaternion[] rest; //Field offset: 0x40
	private Vector3 lastPos; //Field offset: 0x48
	private Vector3 vel; //Field offset: 0x54
	private float phase; //Field offset: 0x60
	private bool started; //Field offset: 0x64

	public DragonTail() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

}

