namespace Unity.U2D.Physics;

[IsReadOnly]
public struct PhysicsHandle : IEquatable<T>
{
	private readonly int m_Index1; //Field offset: 0x0
	private readonly ushort m_World0; //Field offset: 0x4
	private readonly ushort m_Generation; //Field offset: 0x6

	public override bool Equals(object obj) { }

	public bool Equals(PhysicsHandle other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(PhysicsHandle lhs, PhysicsHandle rhs) { }

	public override string ToString() { }

}

