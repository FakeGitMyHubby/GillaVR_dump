//Type is in global namespace

public class MonsterClimb : MonoBehaviour
{
	public static readonly List<MonsterClimb> All; //Field offset: 0x0
	[Tooltip("On the floor at the wall's foot, a little out from it.")]
	public Vector3 bottom; //Field offset: 0x20
	[Tooltip("The wall's top edge (on the floor above, right at the drop).")]
	public Vector3 rim; //Field offset: 0x2C
	[Tooltip("On the floor above, a little back from the edge.")]
	public Vector3 top; //Field offset: 0x38
	[Tooltip("How wide a stretch of wall the link spans (m).")]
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

