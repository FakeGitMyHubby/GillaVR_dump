namespace UnityEngine.UI;

[ExecuteAlways]
public abstract class BaseMeshEffect : UIBehaviour, IEnumerable<TSource>
{
	private Graphic m_Graphic; //Field offset: 0x20

	protected Graphic graphic
	{
		 get { } //Length: 160
	}

	protected BaseMeshEffect() { }

	protected Graphic get_graphic() { }

	public virtual void ModifyMesh(Mesh mesh) { }

	public abstract void ModifyMesh(VertexHelper vh) { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

}

