namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Raycast Receiver")]
[RequireComponent(typeof(CanvasRenderer))]
public class RaycastReceiver : Graphic
{

	public override Color color
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public override Material material
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RaycastReceiver() { }

	public override Color get_color() { }

	public override Material get_material() { }

	protected override void OnPopulateMesh(VertexHelper vh) { }

	public override void set_color(Color value) { }

	public override void set_material(Material value) { }

}

