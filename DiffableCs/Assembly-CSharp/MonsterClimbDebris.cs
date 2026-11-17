//Type is in global namespace

[RequireComponent(typeof(MonsterBrain))]
public class MonsterClimbDebris : MonoBehaviour
{
	[Tooltip("Chips knocked off per metre it climbs.")]
	public float chipsPerMetre; //Field offset: 0x20
	[Tooltip("Dust puffed off per metre it climbs.")]
	public float dustPerMetre; //Field offset: 0x24
	private MonsterBrain brain; //Field offset: 0x28
	private Debris debris; //Field offset: 0x30
	private float lastY; //Field offset: 0x38
	private float chipDue; //Field offset: 0x3C
	private float dustDue; //Field offset: 0x40
	private float reach; //Field offset: 0x44
	private bool onWall; //Field offset: 0x48

	public MonsterClimbDebris() { }

	private void LateUpdate() { }

	private void Start() { }

}

