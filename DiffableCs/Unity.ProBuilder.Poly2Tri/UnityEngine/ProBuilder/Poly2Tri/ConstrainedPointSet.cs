namespace UnityEngine.ProBuilder.Poly2Tri;

internal class ConstrainedPointSet : PointSet
{
	[CompilerGenerated]
	private int[] <EdgeIndex>k__BackingField; //Field offset: 0x20

	public int[] EdgeIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override TriangulationMode TriangulationMode
	{
		 get { } //Length: 8
	}

	public ConstrainedPointSet(List<TriangulationPoint> points, int[] index) { }

	[CompilerGenerated]
	public int[] get_EdgeIndex() { }

	public override TriangulationMode get_TriangulationMode() { }

	public override void Prepare(TriangulationContext tcx) { }

	[CompilerGenerated]
	private void set_EdgeIndex(int[] value) { }

}

