namespace UnityEngine.ProBuilder.Poly2Tri;

internal class PointSet : T
{
	private IList<TriangulationPoint> <Points>k__BackingField; //Field offset: 0x10
	private IList<DelaunayTriangle> <Triangles>k__BackingField; //Field offset: 0x18

	public IList<TriangulationPoint> Points
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public IList<DelaunayTriangle> Triangles
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public virtual TriangulationMode TriangulationMode
	{
		 get { } //Length: 8
	}

	public PointSet(List<TriangulationPoint> points) { }

	public void AddTriangle(DelaunayTriangle t) { }

	public void AddTriangles(IEnumerable<DelaunayTriangle> list) { }

	public void ClearTriangles() { }

	public IList<TriangulationPoint> get_Points() { }

	public IList<DelaunayTriangle> get_Triangles() { }

	public virtual TriangulationMode get_TriangulationMode() { }

	public virtual void Prepare(TriangulationContext tcx) { }

	private void set_Points(IList<TriangulationPoint> value) { }

	private void set_Triangles(IList<DelaunayTriangle> value) { }

}

