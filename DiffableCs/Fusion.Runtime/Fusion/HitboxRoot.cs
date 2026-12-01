namespace Fusion;

public class HitboxRoot : NetworkBehaviour
{
	public enum ConfigFlags : int
	{
		ReinitializeHitboxesBeforeRegistration = null,
		IncludeInactiveHitboxes = null,
		Legacy = null,
		Default = null,
	}

	internal class HitboxComparerX : IPropertyBag<TContainer[]>
	{

		public HitboxComparerX() { }

		public int Compare(HitboxRoot a, HitboxRoot b) { }

	}

	internal class HitboxComparerY : T
	{

		public HitboxComparerY() { }

		public int Compare(HitboxRoot a, HitboxRoot b) { }

	}

	private static class RecyclableList`1
	{
		public static List<T> List; //Field offset: 0x0

		private static RecyclableList`1() { }

	}

	private const int WORD_COUNT = null; //Field offset: 0x0
	public const int MAX_HITBOXES = null; //Field offset: 0x0
	public ConfigFlags Config; //Field offset: 0x68
	public float BroadRadius; //Field offset: 0x6C
	public Vector3 Offset; //Field offset: 0x70
	public Color GizmosColor; //Field offset: 0x7C
	public Hitbox[] Hitboxes; //Field offset: 0x90
	private HitboxManager <Manager>k__BackingField; //Field offset: 0x98
	internal Transform CachedTransform; //Field offset: 0xA0

	public bool HitboxRootActive
	{
		 get { } //Length: 92
		 set { } //Length: 108
	}

	public bool InInterest
	{
		 get { } //Length: 180
	}

	public HitboxManager Manager
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal bool Registered
	{
		 get { } //Length: 32
	}

	public HitboxRoot() { }

	private void Awake() { }

	internal void DeregisterColliders(IHitboxColliderContainer container) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	protected virtual void DrawGizmos(Color color, ref Matrix4x4 localToWorldMatrix) { }

	public bool get_HitboxRootActive() { }

	public bool get_InInterest() { }

	public HitboxManager get_Manager() { }

	internal bool get_Registered() { }

	internal Bounds GetBounds() { }

	public void InitHitboxes() { }

	public bool IsHitboxActive(Hitbox hitbox) { }

	internal bool IsHitboxActiveFastUnchecked(Hitbox hitbox) { }

	public void OnDrawGizmos() { }

	internal void RegisterColliders(IHitboxColliderContainer container, int tick) { }

	public void set_HitboxRootActive(bool value) { }

	internal void set_Manager(HitboxManager value) { }

	public void SetHitboxActive(Hitbox hitbox, bool setActive) { }

	internal void SetHitboxActiveFastUnchecked(Hitbox hitbox, bool setActive) { }

	public void SetMinBoundingRadius() { }

}

