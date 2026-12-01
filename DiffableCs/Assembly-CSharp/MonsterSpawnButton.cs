//Type is in global namespace

public class MonsterSpawnButton : MonoBehaviour
{
	private static readonly List<GameObject> Spawned; //Field offset: 0x0
	public GameObject prefab; //Field offset: 0x20
	public Transform[] hands; //Field offset: 0x28
	public Transform head; //Field offset: 0x30
	public float radius; //Field offset: 0x38
	public float minDistance; //Field offset: 0x3C
	public float maxDistance; //Field offset: 0x40
	private float cooldown; //Field offset: 0x44
	private Vector3 baseScale; //Field offset: 0x48

	private static MonsterSpawnButton() { }

	public MonsterSpawnButton() { }

	private static void Clear() { }

	public void Click() { }

	private void Press() { }

	private void Spawn() { }

	private void Start() { }

	private void Update() { }

}

