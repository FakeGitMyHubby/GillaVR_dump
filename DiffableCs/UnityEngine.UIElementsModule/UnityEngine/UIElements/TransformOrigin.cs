namespace UnityEngine.UIElements;

public struct TransformOrigin : T
{
	private class ZProperty
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ZProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override float GetValue(ref TransformOrigin container) { }

		public override void SetValue(ref TransformOrigin container, float value) { }

	}

	[SerializeField]
	private Length m_X; //Field offset: 0x0
	[SerializeField]
	private Length m_Y; //Field offset: 0x8
	[SerializeField]
	private float m_Z; //Field offset: 0x10

	public Length x
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length y
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float z
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TransformOrigin(Length x, Length y, float z) { }

	internal TransformOrigin(Vector3 vector) { }

	public bool Equals(TransformOrigin other) { }

	public override bool Equals(object obj) { }

	public Length get_x() { }

	public Length get_y() { }

	public float get_z() { }

	public override int GetHashCode() { }

	public static TransformOrigin Initial() { }

	public static bool op_Equality(TransformOrigin lhs, TransformOrigin rhs) { }

	public static bool op_Inequality(TransformOrigin lhs, TransformOrigin rhs) { }

	public void set_x(Length value) { }

	public void set_y(Length value) { }

	public void set_z(float value) { }

	public override string ToString() { }

}

