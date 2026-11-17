namespace UnityEngine.ProBuilder.Poly2Tri;

internal class DTSweepContext : TriangulationContext
{
	private readonly float ALPHA; //Field offset: 0x40
	public AdvancingFront Front; //Field offset: 0x48
	[CompilerGenerated]
	private TriangulationPoint <Head>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool IsDebugEnabled
	{
		 get { } //Length: 8
		protected set { } //Length: 152
	}

	public TriangulationPoint Tail
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DTSweepContext() { }

	public void AddNode(AdvancingFrontNode node) { }

	public override void Clear() { }

	public void CreateAdvancingFront() { }

	public void FinalizeTriangulation() { }

	public override TriangulationAlgorithm get_Algorithm() { }

	[CompilerGenerated]
	public TriangulationPoint get_Head() { }

	public override bool get_IsDebugEnabled() { }

	[CompilerGenerated]
	public TriangulationPoint get_Tail() { }

	public AdvancingFrontNode LocateNode(TriangulationPoint point) { }

	public void MapTriangleToNodes(DelaunayTriangle t) { }

	public void MeshClean(DelaunayTriangle triangle) { }

	private void MeshCleanReq(DelaunayTriangle triangle) { }

	public override TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b) { }

	public override void PrepareTriangulation(Triangulatable t) { }

	public void RemoveFromList(DelaunayTriangle triangle) { }

	public void RemoveNode(AdvancingFrontNode node) { }

	[CompilerGenerated]
	public void set_Head(TriangulationPoint value) { }

	protected override void set_IsDebugEnabled(bool value) { }

	[CompilerGenerated]
	public void set_Tail(TriangulationPoint value) { }

}

