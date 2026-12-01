namespace Fusion;

public class Hitbox : Behaviour
{
	public HitboxTypes Type; //Field offset: 0x20
	public float SphereRadius; //Field offset: 0x24
	public float CapsuleRadius; //Field offset: 0x28
	public Vector3 BoxExtents; //Field offset: 0x2C
	public float CapsuleExtents; //Field offset: 0x38
	public Vector3 Offset; //Field offset: 0x3C
	public HitboxRoot Root; //Field offset: 0x48
	internal int _hitboxIndex; //Field offset: 0x50
	private int <ColliderIndex>k__BackingField; //Field offset: 0x54
	public Color GizmosColor; //Field offset: 0x58
	private int _cachedLayerMask; //Field offset: 0x68
	private Transform _cachedTransform; //Field offset: 0x70

	internal Vector3 AbsBoxExtents
	{
		 get { } //Length: 24
	}

	internal float AbsCapsuleRadius
	{
		 get { } //Length: 12
	}

	internal float AbsSphereRadius
	{
		 get { } //Length: 12
	}

	internal Vector3 CapsuleBottomCenter
	{
		 get { } //Length: 148
	}

	internal Vector3 CapsuleTopCenter
	{
		 get { } //Length: 148
	}

	public int ColliderIndex
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool HitboxActive
	{
		 get { } //Length: 32
		 set { } //Length: 36
	}

	public int HitboxIndex
	{
		 get { } //Length: 8
	}

	internal uint HitboxMask
	{
		 get { } //Length: 104
	}

	public Vector3 Position
	{
		 get { } //Length: 120
	}

	public Hitbox() { }

	private void Awake() { }

	internal void CacheInfo() { }

	protected virtual void DrawGizmos(Color color, ref Matrix4x4 localToWorldMatrix) { }

	internal Vector3 get_AbsBoxExtents() { }

	internal float get_AbsCapsuleRadius() { }

	internal float get_AbsSphereRadius() { }

	internal Vector3 get_CapsuleBottomCenter() { }

	internal Vector3 get_CapsuleTopCenter() { }

	public int get_ColliderIndex() { }

	public bool get_HitboxActive() { }

	public int get_HitboxIndex() { }

	internal uint get_HitboxMask() { }

	public Vector3 get_Position() { }

	public void OnDrawGizmos() { }

	internal void set_ColliderIndex(int value) { }

	public void set_HitboxActive(bool value) { }

	internal void SetColliderData(ref HitboxCollider c, int tick) { }

	public void SetLayer(int layer) { }

}

