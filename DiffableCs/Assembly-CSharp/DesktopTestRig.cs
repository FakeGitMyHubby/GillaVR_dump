//Type is in global namespace

public class DesktopTestRig : MonoBehaviour
{
	private static readonly Quaternion GripFromAim; //Field offset: 0x0
	public Transform head; //Field offset: 0x20
	public Transform leftHand; //Field offset: 0x28
	public Transform rightHand; //Field offset: 0x30
	public float moveSpeed; //Field offset: 0x38
	public float lookSpeed; //Field offset: 0x3C
	private float yaw; //Field offset: 0x40
	private float pitch; //Field offset: 0x44
	private bool active; //Field offset: 0x48

	private static DesktopTestRig() { }

	public DesktopTestRig() { }

	private void Start() { }

	private void Update() { }

}

