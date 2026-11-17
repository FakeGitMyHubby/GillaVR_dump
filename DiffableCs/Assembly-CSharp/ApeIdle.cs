//Type is in global namespace

public class ApeIdle : MonoBehaviour
{
	[Tooltip("How much it moves (1: a gentle idle).")]
	public float amount; //Field offset: 0x20
	[Tooltip("How quickly.")]
	public float speed; //Field offset: 0x24
	private Transform spine; //Field offset: 0x28
	private Transform neck; //Field offset: 0x30
	private Transform head; //Field offset: 0x38
	private Transform armL; //Field offset: 0x40
	private Transform armR; //Field offset: 0x48
	private Transform foreL; //Field offset: 0x50
	private Transform foreR; //Field offset: 0x58
	private Quaternion spineRest; //Field offset: 0x60
	private Quaternion neckRest; //Field offset: 0x70
	private Quaternion headRest; //Field offset: 0x80
	private Quaternion armLRest; //Field offset: 0x90
	private Quaternion armRRest; //Field offset: 0xA0
	private Quaternion foreLRest; //Field offset: 0xB0
	private Quaternion foreRRest; //Field offset: 0xC0
	private Vector3 rest; //Field offset: 0xD0
	private float phase; //Field offset: 0xDC

	public ApeIdle() { }

	private void Awake() { }

	private void LateUpdate() { }

}

