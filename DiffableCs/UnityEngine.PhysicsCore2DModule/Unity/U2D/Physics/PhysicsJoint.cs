namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsJoint : T
{
	internal struct PhysicsBuffer : IEquatable<T>
	{
		private nint m_Buffer; //Field offset: 0x0
		private int m_Size; //Field offset: 0x8
		private Allocator m_Allocator; //Field offset: 0xC

		public bool isEmpty
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public bool isValid
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public PhysicsBuffer() { }

		public void Dispose() { }

		[IsReadOnly]
		public bool get_isEmpty() { }

		[IsReadOnly]
		public bool get_isValid() { }

		[IsReadOnly]
		public NativeArray<T> ToNativeArray() { }

		[IsReadOnly]
		public ReadOnlySpan<T> ToReadOnlySpan() { }

		[IsReadOnly]
		public Span<T> ToSpan() { }

		[IsReadOnly]
		public override string ToString() { }

	}

	private readonly PhysicsHandle m_PhysicsHandle; //Field offset: 0x0

	public object callbackTarget
	{
		 get { } //Length: 68
	}

	public bool isValid
	{
		 get { } //Length: 72
	}

	public JointType jointType
	{
		 get { } //Length: 68
	}

	public override bool Equals(object obj) { }

	public bool Equals(PhysicsJoint other) { }

	public object get_callbackTarget() { }

	public bool get_isValid() { }

	public JointType get_jointType() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

