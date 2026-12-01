namespace Fusion;

public struct NetworkPrefabRef : T, IStyleValue<TValue>, T
{
	public struct <RawGuidValue>e__FixedBuffer
	{
		public long FixedElementField; //Field offset: 0x0

	}

	public sealed class EqualityComparer : IStyleValue<TValue>
	{

		public EqualityComparer() { }

		public bool Equals(NetworkPrefabRef x, NetworkPrefabRef y) { }

		public int GetHashCode(NetworkPrefabRef obj) { }

	}

	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_GUID_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_GUID_VALUE = null; //Field offset: 0x0
	internal const int BYTE_OF__DATA0 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__DATA0 = null; //Field offset: 0x0
	internal const int BYTE_OF__DATA1 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__DATA1 = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public <RawGuidValue>e__FixedBuffer RawGuidValue; //Field offset: 0x0
	private long _data0; //Field offset: 0x0
	private long _data1; //Field offset: 0x8

	public static NetworkPrefabRef Empty
	{
		 get { } //Length: 12
	}

	public bool IsValid
	{
		 get { } //Length: 32
	}

	public NetworkPrefabRef(string guid) { }

	public NetworkPrefabRef(long data0, long data1) { }

	public NetworkPrefabRef(byte[] guid) { }

	public NetworkPrefabRef(byte* guid) { }

	public int CompareTo(NetworkPrefabRef other) { }

	public override bool Equals(object obj) { }

	public bool Equals(NetworkPrefabRef other) { }

	public static NetworkPrefabRef get_Empty() { }

	public bool get_IsValid() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkPrefabRef a, NetworkPrefabRef b) { }

	public static NetworkObjectGuid op_Explicit(NetworkPrefabRef t) { }

	public static Guid op_Implicit(NetworkPrefabRef guid) { }

	public static NetworkPrefabRef op_Implicit(Guid guid) { }

	public static bool op_Inequality(NetworkPrefabRef a, NetworkPrefabRef b) { }

	public static NetworkPrefabRef Parse(string str) { }

	public override string ToString() { }

	public string ToString(string format) { }

	public string ToUnityGuidString() { }

	public static bool TryParse(string str, out NetworkPrefabRef guid) { }

}

