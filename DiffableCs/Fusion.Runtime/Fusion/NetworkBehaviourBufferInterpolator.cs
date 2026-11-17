namespace Fusion;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct NetworkBehaviourBufferInterpolator
{
	public readonly NetworkBehaviour Behaviour; //Field offset: 0x0
	public readonly NetworkBehaviourBuffer From; //Field offset: 0x8
	public readonly NetworkBehaviourBuffer To; //Field offset: 0x18
	public readonly float Alpha; //Field offset: 0x28
	public readonly bool Valid; //Field offset: 0x2C

	public NetworkBehaviourBufferInterpolator(NetworkBehaviour nb) { }

	public float Angle(string property) { }

	public float Angle(PropertyReader<Angle> property) { }

	[Obsolete("Use NetworkBool instead. It is strongly recommended to use NetworkBool instead of bool. For interpolating a bool Select can be used if necessary.", False)]
	public bool Bool(PropertyReader<bool> property) { }

	[Obsolete("Use NetworkBool instead. It is strongly recommended to use NetworkBool instead of bool. For interpolating a bool Select can be used if necessary.", False)]
	public bool Bool(string property) { }

	public float Float(string property) { }

	public float Float(PropertyReader<float> property) { }

	public int Int(string property) { }

	public int Int(PropertyReader<int> property) { }

	public NetworkBool NetworkBool(string property) { }

	public NetworkBool NetworkBool(PropertyReader<NetworkBool> property) { }

	public static bool op_Implicit(NetworkBehaviourBufferInterpolator i) { }

	public Quaternion Quaternion(PropertyReader<Quaternion> property) { }

	public Quaternion Quaternion(string property) { }

	public T Select(string property) { }

	public T Select(PropertyReader<T> property) { }

	public Vector2 Vector2(string property) { }

	public Vector2 Vector2(PropertyReader<Vector2> property) { }

	public Vector3 Vector3(string property) { }

	public Vector3 Vector3(PropertyReader<Vector3> property) { }

	public Vector4 Vector4(string property) { }

	public Vector4 Vector4(PropertyReader<Vector4> property) { }

}

