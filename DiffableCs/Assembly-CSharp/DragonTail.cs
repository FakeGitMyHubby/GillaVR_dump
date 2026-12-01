//Type is in global namespace

public class DragonTail : MonoBehaviour
{
	public Transform[] segments; //Field offset: 0x20
	public float swish; //Field offset: 0x28
	public float swishRate; //Field offset: 0x2C
	public float fastBoost; //Field offset: 0x30
	public float drag; //Field offset: 0x34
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

