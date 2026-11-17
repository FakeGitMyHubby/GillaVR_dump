//Type is in global namespace

[CreateAssetMenu(menuName = "Gilla/Monster Catalog")]
public class MonsterCatalog : ScriptableObject
{
	private struct Target
	{
		public Transform head; //Field offset: 0x0
		public PlayerRef player; //Field offset: 0x8
		public bool local; //Field offset: 0xC
		public float voice; //Field offset: 0x10
		public GillaDummy dummy; //Field offset: 0x18

	}

	private static MonsterCatalog loaded; //Field offset: 0x0
	public Entry[] monsters; //Field offset: 0x18

	public MonsterCatalog() { }

	public static MonsterCatalog Get() { }

	public static Entry Of(int monster) { }

}

