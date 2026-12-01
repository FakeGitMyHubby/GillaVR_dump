namespace UnityEngine.ProBuilder.Poly2Tri;

internal class DTSweepContext : TriangulationContext
{
	private readonly float ALPHA; //Field offset: 0x40
	public AdvancingFront Front; //Field offset: 0x48
	private TriangulationPoint <Head>k__BackingField; //Field offset: 0x50
	private TriangulationPoint <Tail>k__BackingField; //Field offset: 0x58
	public DTSweepBasin Basin; //Field offset: 0x60
	public DTSweepEdgeEvent EdgeEvent; //Field offset: 0x68
	private DTSweepPointComparator _comparator; //Field offset: 0x70

	public override TriangulationAlgorithm Algorithm
	{
		 get { } //Length: 8
	}

	public TriangulationPoint Head
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override bool IsDebugEnabled
	{
		 get { } //Length: 8
		protected set { } //Length: 152
	}

	public TriangulationPoint Tail
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DTSweepContext() { }

	public void AddNode(AdvancingFrontNode node) { }

	public override void Clear() { }

	public void CreateAdvancingFront() { }

	public void FinalizeTriangulation() { }

	public override TriangulationAlgorithm get_Algorithm() { }

	public TriangulationPoint get_Head() { }

	public override bool get_IsDebugEnabled() { }

	public TriangulationPoint get_Tail() { }

	public AdvancingFrontNode LocateNode(TriangulationPoint point) { }

	public void MapTriangleToNodes(DelaunayTriangle t) { }

	public void MeshClean(DelaunayTriangle triangle) { }

	private void MeshCleanReq(DelaunayTriangle triangle) { }

	public override TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b) { }

	public override void PrepareTriangulation(Triangulatable t) { }

	public void RemoveFromList(DelaunayTriangle triangle) { }

	public void RemoveNode(AdvancingFrontNode node) { }

	public void set_Head(TriangulationPoint value) { }

	protected override void set_IsDebugEnabled(bool value) { }

	public void set_Tail(TriangulationPoint value) { }

}

