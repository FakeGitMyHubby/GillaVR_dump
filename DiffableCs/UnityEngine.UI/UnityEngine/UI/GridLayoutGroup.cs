namespace UnityEngine.UI;

[AddComponentMenu("Layout/Grid Layout Group", 152)]
[UGUIHelpURL("GridLayoutGroup")]
public class GridLayoutGroup : LayoutGroup
{
	public enum Axis : int
	{
		Horizontal = null,
		Vertical = null,
	}

	public enum Corner : int
	{
		UpperLeft = null,
		UpperRight = null,
		LowerLeft = null,
		LowerRight = null,
	}

	public enum FitMode : int
	{
		Unconstrained = null,
		MinSize = null,
		PreferredSize = null,
	}

	[SerializeField]
	protected Corner m_StartCorner; //Field offset: 0x60
	[SerializeField]
	protected Axis m_StartAxis; //Field offset: 0x64
	[SerializeField]
	protected Vector2 m_CellSize; //Field offset: 0x68
	[SerializeField]
	protected Vector2 m_Spacing; //Field offset: 0x70
	[SerializeField]
	protected Constraint m_Constraint; //Field offset: 0x78
	[SerializeField]
	protected int m_ConstraintCount; //Field offset: 0x7C
	[CompilerGenerated]
	private int <generatedRowCount>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private int <generatedColumnCount>k__BackingField; //Field offset: 0x84

	public Vector2 cellSize
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public Constraint constraint
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public int constraintCount
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public int generatedColumnCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int generatedRowCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Vector2 spacing
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public Axis startAxis
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public Corner startCorner
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	protected GridLayoutGroup() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	public Vector2 get_cellSize() { }

	public Constraint get_constraint() { }

	public int get_constraintCount() { }

	[CompilerGenerated]
	public int get_generatedColumnCount() { }

	[CompilerGenerated]
	public int get_generatedRowCount() { }

	public Vector2 get_spacing() { }

	public Axis get_startAxis() { }

	public Corner get_startCorner() { }

	private void ResetGeneratedCounts() { }

	public void set_cellSize(Vector2 value) { }

	public void set_constraint(Constraint value) { }

	public void set_constraintCount(int value) { }

	[CompilerGenerated]
	private void set_generatedColumnCount(int value) { }

	[CompilerGenerated]
	private void set_generatedRowCount(int value) { }

	public void set_spacing(Vector2 value) { }

	public void set_startAxis(Axis value) { }

	public void set_startCorner(Corner value) { }

	private void SetCellsAlongAxis(int axis) { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

}

