namespace UnityEngine.UIElements.Layout;

[IsReadOnly]
internal struct LayoutConfig
{
	private readonly LayoutDataAccess m_Access; //Field offset: 0x0
	private readonly UnmanagedDataHandle m_Handle; //Field offset: 0x38

	public LayoutBaselineFunction Baseline
	{
		 get { } //Length: 108
	}

	public UnmanagedDataHandle Handle
	{
		 get { } //Length: 8
	}

	public LayoutMeasureFunction Measure
	{
		 get { } //Length: 108
		 set { } //Length: 124
	}

	public float PointScaleFactor
	{
		 get { } //Length: 84
	}

	public PanelTransformFlags TransformFlags
	{
		 get { } //Length: 88
	}

	public static LayoutConfig Undefined
	{
		 get { } //Length: 104
	}

	internal LayoutConfig(LayoutDataAccess access, UnmanagedDataHandle handle) { }

	public LayoutBaselineFunction get_Baseline() { }

	public UnmanagedDataHandle get_Handle() { }

	public LayoutMeasureFunction get_Measure() { }

	public float get_PointScaleFactor() { }

	public PanelTransformFlags get_TransformFlags() { }

	public static LayoutConfig get_Undefined() { }

	public void set_Measure(LayoutMeasureFunction value) { }

}

