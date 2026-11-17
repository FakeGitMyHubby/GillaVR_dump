//Type is in global namespace

public class MonsterDisplay : MonoBehaviour
{
	public class Spawn
	{
		public GameObject prefab; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18
		public float yaw; //Field offset: 0x24

		public Spawn() { }

	}

	public Entry entry; //Field offset: 0x20
	[Tooltip("Its saw shown off, its arm up (RobotSaw.demo).")]
	public bool showOff; //Field offset: 0x28
	private Transform up; //Field offset: 0x30
	private Transform lo; //Field offset: 0x38
	private Transform end; //Field offset: 0x40
	private Transform i1; //Field offset: 0x48
	private Transform p1; //Field offset: 0x50
	private bool hinge; //Field offset: 0x58
	private Vector3 alongUp; //Field offset: 0x5C
	private Vector3 hingeUp; //Field offset: 0x68
	private Vector3 alongLo; //Field offset: 0x74
	private Quaternion restRel; //Field offset: 0x80

	public MonsterDisplay() { }

	[CompilerGenerated]
	internal static Transform <Make>g__B|12_0(string n, ref <>c__DisplayClass12_0 unnamed_param_1) { }

	private void HoldUp() { }

	private void LateUpdate() { }

	public static MonsterDisplay Make(Entry e, bool showOff) { }

	public static Bounds Posed(GameObject go) { }

}

