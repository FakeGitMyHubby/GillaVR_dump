namespace UnityEngine.Rendering;

[AddComponentMenu("Miscellaneous/Volume")]
[ExecuteAlways]
public class Volume : MonoBehaviour
{
	[FormerlySerializedAs("isGlobal")]
	[SerializeField]
	private bool m_IsGlobal; //Field offset: 0x20
	[Delayed]
	[FormerlySerializedAs("m_Priority")]
	public float priority; //Field offset: 0x24
	[FormerlySerializedAs("m_BlendDistance")]
	public float blendDistance; //Field offset: 0x28
	[FormerlySerializedAs("m_Weight")]
	[Range(0, 1)]
	public float weight; //Field offset: 0x2C
	public VolumeProfile sharedProfile; //Field offset: 0x30
	private readonly List<Collider> m_Colliders; //Field offset: 0x38
	private GameObject m_CachedGameObject; //Field offset: 0x40
	private int m_PreviousLayer; //Field offset: 0x48
	private float m_PreviousPriority; //Field offset: 0x4C
	private VolumeProfile m_InternalProfile; //Field offset: 0x50

	internal GameObject cachedGameObject
	{
		 get { } //Length: 8
	}

	public List<Collider> colliders
	{
		 get { } //Length: 8
	}

	public bool isGlobal
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public VolumeProfile profile
	{
		 get { } //Length: 764
		 set { } //Length: 8
	}

	internal VolumeProfile profileRef
	{
		 get { } //Length: 120
	}

	public Volume() { }

	internal GameObject get_cachedGameObject() { }

	public List<Collider> get_colliders() { }

	public bool get_isGlobal() { }

	public VolumeProfile get_profile() { }

	internal VolumeProfile get_profileRef() { }

	public bool HasInstantiatedProfile() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void set_isGlobal(bool value) { }

	public void set_profile(VolumeProfile value) { }

	private void Update() { }

	public void UpdateColliders() { }

	internal void UpdateLayer() { }

	internal void UpdatePriority() { }

}

