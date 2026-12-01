//Type is in global namespace

public class MonsterClimb : MonoBehaviour
{
	public static readonly List<MonsterClimb> All; //Field offset: 0x0
	public Vector3 bottom; //Field offset: 0x20
	public Vector3 rim; //Field offset: 0x2C
	public Vector3 top; //Field offset: 0x38
	public float width; //Field offset: 0x44
	private NavMeshLinkInstance link; //Field offset: 0x48

	public Vector3 Into
	{
		 get { } //Length: 312
	}

	private static MonsterClimb() { }

	public MonsterClimb() { }

	public Vector3 get_Into() { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	private void Start() { }

	public static MonsterClimb Up(Vector3 at, Vector3 next, float near = null) { }

}

