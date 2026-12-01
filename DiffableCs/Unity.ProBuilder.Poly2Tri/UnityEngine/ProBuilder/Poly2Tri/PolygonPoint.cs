namespace UnityEngine.ProBuilder.Poly2Tri;

internal class PolygonPoint : TriangulationPoint
{
	private PolygonPoint <Next>k__BackingField; //Field offset: 0x30
	private PolygonPoint <Previous>k__BackingField; //Field offset: 0x38

	public PolygonPoint Next
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PolygonPoint Previous
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PolygonPoint(double x, double y, int index = null) { }

	public PolygonPoint get_Next() { }

	public PolygonPoint get_Previous() { }

	public void set_Next(PolygonPoint value) { }

	public void set_Previous(PolygonPoint value) { }

}

