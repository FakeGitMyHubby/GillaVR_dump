namespace UnityEngine.ProBuilder.Shapes;

public class Stairs : Shape
{
	private StepGenerationType m_StepGenerationType; //Field offset: 0x10
	private float m_StepsHeight; //Field offset: 0x14
	private int m_StepsCount; //Field offset: 0x18
	private bool m_HomogeneousSteps; //Field offset: 0x1C
	private float m_Circumference; //Field offset: 0x20
	private bool m_Sides; //Field offset: 0x24
	private float m_InnerRadius; //Field offset: 0x28

	internal float circumference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal float innerRadius
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool sides
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int stepsCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Stairs() { }

	private Bounds BuildCurvedStairs(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	private Bounds BuildStairs(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	public override void CopyShape(Shape shape) { }

	internal float get_circumference() { }

	internal float get_innerRadius() { }

	public bool get_sides() { }

	internal int get_stepsCount() { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal void set_circumference(float value) { }

	internal void set_innerRadius(float value) { }

	public void set_sides(bool value) { }

	internal void set_stepsCount(int value) { }

	internal override void SetParametersToBuiltInShape() { }

	public override Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

