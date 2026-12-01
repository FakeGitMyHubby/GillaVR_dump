//Type is in global namespace

public class CosmeticMotion : MonoBehaviour
{
	public class Limb
	{
		public Transform bone; //Field offset: 0x10
		public Transform tip; //Field offset: 0x18
		public float stiffness; //Field offset: 0x20
		public float damping; //Field offset: 0x24
		public float sag; //Field offset: 0x28
		public float maxAngle; //Field offset: 0x2C
		public Quaternion rest; //Field offset: 0x30
		public Vector3 at; //Field offset: 0x40
		public Vector3 vel; //Field offset: 0x4C
		public Vector3 lastTip; //Field offset: 0x58

		public Limb() { }

	}

	public float spinPerMetre; //Field offset: 0x20
	public float maxSpin; //Field offset: 0x24
	public float idleSpin; //Field offset: 0x28
	public float spinDown; //Field offset: 0x2C
	public float swayStiffness; //Field offset: 0x30
	public float swayDamping; //Field offset: 0x34
	public float swayPerAccel; //Field offset: 0x38
	public float maxSway; //Field offset: 0x3C
	private readonly List<Part> spins; //Field offset: 0x40
	private readonly List<Part> sways; //Field offset: 0x48
	private Vector3 lastPos; //Field offset: 0x50
	private float spinAngle; //Field offset: 0x5C
	private float spinSpeed; //Field offset: 0x60
	private bool started; //Field offset: 0x64

	public CosmeticMotion() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private static Vector3 Tip(Part p) { }

}

