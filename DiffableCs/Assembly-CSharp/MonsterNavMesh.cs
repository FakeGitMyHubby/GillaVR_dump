//Type is in global namespace

public class MonsterNavMesh : MonoBehaviour
{
	public class Arm
	{
		public GoreSection section; //Field offset: 0x10
		public string upper; //Field offset: 0x18
		public string lower; //Field offset: 0x20
		public string hand; //Field offset: 0x28
		public Vector3 cut; //Field offset: 0x30
		public Vector3 way; //Field offset: 0x3C
		public float radius; //Field offset: 0x48
		public float clear; //Field offset: 0x4C
		public Mesh piece; //Field offset: 0x50
		public int[] slots; //Field offset: 0x58

		public Arm() { }

	}

	private static int live; //Field offset: 0x0
	private static BoxCollider[] barriers; //Field offset: 0x8
	public NavMeshData data; //Field offset: 0x20
	private NavMeshDataInstance instance; //Field offset: 0x28

	public static bool Ready
	{
		 get { } //Length: 80
	}

	public MonsterNavMesh() { }

	public static bool Barred(Vector3 at) { }

	public static bool get_Ready() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

