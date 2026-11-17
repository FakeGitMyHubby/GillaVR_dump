namespace UnityEngine.ProBuilder.Poly2Tri;

internal class TriangulationPoint
{
	public const int INSERTED_INDEX = null; //Field offset: 0x0
	public const int INVALID_INDEX = null; //Field offset: 0x0
	[CompilerGenerated]
	private List<DTSweepConstraint> <Edges>k__BackingField; //Field offset: 0x10
	public double X; //Field offset: 0x18
	public double Y; //Field offset: 0x20
	public int Index; //Field offset: 0x28

	public List<DTSweepConstraint> Edges
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool HasEdges
	{
		 get { } //Length: 16
	}

	public float Xf
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float Yf
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public TriangulationPoint(double x, double y, int index = null) { }

	public void AddEdge(DTSweepConstraint e) { }

	[CompilerGenerated]
	public List<DTSweepConstraint> get_Edges() { }

	public bool get_HasEdges() { }

	public float get_Xf() { }

	public float get_Yf() { }

	[CompilerGenerated]
	private void set_Edges(List<DTSweepConstraint> value) { }

	public void set_Xf(float value) { }

	public void set_Yf(float value) { }

	public override string ToString() { }

}

