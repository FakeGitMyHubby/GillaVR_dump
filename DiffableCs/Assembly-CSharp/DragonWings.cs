//Type is in global namespace

public class DragonWings : MonoBehaviour
{
	public Transform wingL; //Field offset: 0x20
	public Transform wingR; //Field offset: 0x28
	public Transform tipL; //Field offset: 0x30
	public Transform tipR; //Field offset: 0x38
	public Vector3 fold; //Field offset: 0x40
	public Vector3 tipFold; //Field offset: 0x4C
	public float airUp; //Field offset: 0x58
	public float airAlong; //Field offset: 0x5C
	public float stiffness; //Field offset: 0x60
	public float damping; //Field offset: 0x64
	public float beat; //Field offset: 0x68
	public float beatRate; //Field offset: 0x6C
	private Quaternion restL; //Field offset: 0x70
	private Quaternion restR; //Field offset: 0x80
	private Quaternion restTipL; //Field offset: 0x90
	private Quaternion restTipR; //Field offset: 0xA0
	private Vector3 lastPos; //Field offset: 0xB0
	private Vector3 vel; //Field offset: 0xBC
	private float open; //Field offset: 0xC8
	private float openSpeed; //Field offset: 0xCC
	private float airFor; //Field offset: 0xD0
	private float groundFor; //Field offset: 0xD4
	private float phase; //Field offset: 0xD8
	private float flap; //Field offset: 0xDC
	private bool started; //Field offset: 0xE0
	private bool ready; //Field offset: 0xE1

	public DragonWings() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private void Pose(Transform wing, Transform tip, Quaternion rest, Quaternion tipRest, float side, float swing) { }

	public void Show(float openness) { }

}

