namespace UnityEngine.ProBuilder.Poly2Tri;

internal class ConstrainedPointSet : PointSet
{
	private int[] <EdgeIndex>k__BackingField; //Field offset: 0x20

	public int[] EdgeIndex
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public override TriangulationMode TriangulationMode
	{
		 get { } //Length: 8
	}

	public ConstrainedPointSet(List<TriangulationPoint> points, int[] index) { }

	public int[] get_EdgeIndex() { }

	public override TriangulationMode get_TriangulationMode() { }

	public override void Prepare(TriangulationContext tcx) { }

	private void set_EdgeIndex(int[] value) { }

}

