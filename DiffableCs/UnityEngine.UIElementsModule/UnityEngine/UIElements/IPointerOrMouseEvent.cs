namespace UnityEngine.UIElements;

internal interface IPointerOrMouseEvent
{

	public Vector3 deltaPosition
	{
		 set { } //Length: 0
	}

	public Nullable<Ray> panelRay
	{
		 get { } //Length: 0
	}

	public Vector3 position
	{
		 get { } //Length: 0
	}

	public Nullable<Ray> get_panelRay() { }

	public Vector3 get_position() { }

	public void set_deltaPosition(Vector3 value) { }

}

