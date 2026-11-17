namespace UnityEngine.ProBuilder.Poly2Tri;

internal class PointSet : IEquatable<T>
{
	[CompilerGenerated]
	private IList<TriangulationPoint> <Points>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IList<DelaunayTriangle> <Triangles>k__BackingField; //Field offset: 0x18

	public IList<TriangulationPoint> Points
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public IList<DelaunayTriangle> Triangles
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	[CompilerGenerated]
	public IList<TriangulationPoint> get_Points() { }

	[CompilerGenerated]
	public IList<DelaunayTriangle> get_Triangles() { }

	public virtual TriangulationMode get_TriangulationMode() { }

	public virtual void Prepare(TriangulationContext tcx) { }

	[CompilerGenerated]
	private void set_Points(IList<TriangulationPoint> value) { }

	[CompilerGenerated]
	private void set_Triangles(IList<DelaunayTriangle> value) { }

}

