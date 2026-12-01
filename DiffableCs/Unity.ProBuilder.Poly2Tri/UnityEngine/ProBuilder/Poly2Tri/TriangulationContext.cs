namespace UnityEngine.ProBuilder.Poly2Tri;

internal abstract class TriangulationContext
{
	private TriangulationDebugContext <DebugContext>k__BackingField; //Field offset: 0x10
	public readonly List<DelaunayTriangle> Triangles; //Field offset: 0x18
	public readonly List<TriangulationPoint> Points; //Field offset: 0x20
	private TriangulationMode <TriangulationMode>k__BackingField; //Field offset: 0x28
	private Triangulatable <Triangulatable>k__BackingField; //Field offset: 0x30
	private int <StepCount>k__BackingField; //Field offset: 0x38
	private bool <IsDebugEnabled>k__BackingField; //Field offset: 0x3C

	public abstract TriangulationAlgorithm Algorithm
	{
		 get { } //Length: 0
	}

	public TriangulationDebugContext DebugContext
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public DTSweepDebugContext DTDebugContext
	{
		 get { } //Length: 124
	}

	public virtual bool IsDebugEnabled
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int StepCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Triangulatable Triangulatable
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public TriangulationMode TriangulationMode
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	protected TriangulationContext() { }

	public virtual void Clear() { }

	public void Done() { }

	public abstract TriangulationAlgorithm get_Algorithm() { }

	public TriangulationDebugContext get_DebugContext() { }

	public DTSweepDebugContext get_DTDebugContext() { }

	public virtual bool get_IsDebugEnabled() { }

	public int get_StepCount() { }

	public Triangulatable get_Triangulatable() { }

	public TriangulationMode get_TriangulationMode() { }

	public abstract TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b) { }

	public virtual void PrepareTriangulation(Triangulatable t) { }

	protected void set_DebugContext(TriangulationDebugContext value) { }

	protected virtual void set_IsDebugEnabled(bool value) { }

	private void set_StepCount(int value) { }

	private void set_Triangulatable(Triangulatable value) { }

	protected void set_TriangulationMode(TriangulationMode value) { }

	public void Update(string message) { }

}

