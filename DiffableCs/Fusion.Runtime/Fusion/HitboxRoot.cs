namespace Fusion;

[AddComponentMenu("Fusion/Lag Compensation/Hitbox Root")]
[DisallowMultipleComponent]
[HelpURL("https://doc.photonengine.com/fusion/v2/manual/advanced/lag-compensation")]
[NetworkBehaviourWeaved(1)]
public class HitboxRoot : NetworkBehaviour
{
	[Flags]
	public enum ConfigFlags : int
	{
		ReinitializeHitboxesBeforeRegistration = null,
		IncludeInactiveHitboxes = null,
		Legacy = null,
		Default = null,
	}

	internal class HitboxComparerX : T
	{

		public HitboxComparerX() { }

		public int Compare(HitboxRoot a, HitboxRoot b) { }

	}

	internal class HitboxComparerY : Action<long>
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
	[InlineHelp]
	public ConfigFlags Config; //Field offset: 0x68
	[InlineHelp]
	[Unit(16)]
	public float BroadRadius; //Field offset: 0x6C
	[InlineHelp]
	public Vector3 Offset; //Field offset: 0x70
	[InlineHelp]
	public Color GizmosColor; //Field offset: 0x7C
	[InlineHelp]
	[Space(4)]
	public Hitbox[] Hitboxes; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	[CompilerGenerated]
	public HitboxManager get_Manager() { }

	internal bool get_Registered() { }

	internal Bounds GetBounds() { }

	[EditorButton("Find Hitboxes", 1, 0, False)]
	public void InitHitboxes() { }

	public bool IsHitboxActive(Hitbox hitbox) { }

	internal bool IsHitboxActiveFastUnchecked(Hitbox hitbox) { }

	public void OnDrawGizmos() { }

	internal void RegisterColliders(IHitboxColliderContainer container, int tick) { }

	public void set_HitboxRootActive(bool value) { }

	[CompilerGenerated]
	internal void set_Manager(HitboxManager value) { }

	public void SetHitboxActive(Hitbox hitbox, bool setActive) { }

	internal void SetHitboxActiveFastUnchecked(Hitbox hitbox, bool setActive) { }

	[EditorButton("Quick Set BroadRadius", 2, 0, True)]
	public void SetMinBoundingRadius() { }

}

