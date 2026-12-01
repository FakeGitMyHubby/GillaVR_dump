namespace Fusion;

public struct PlayerRef : T, IReadOnlyList<JToken>
{
	internal class DebuggerProxy
	{
		internal class DebuggerProxy
		{
			internal class DebuggerProxy
			{
				public class ScriptableObjectData
				{
					public string UnityAssetPath; //Field offset: 0x10
					public string UnityAssetGuid; //Field offset: 0x18
					public long UnityFileId; //Field offset: 0x20
					public string Id; //Field offset: 0x28
					public string TypeName; //Field offset: 0x30
					public string Name; //Field offset: 0x38
					public string Data; //Field offset: 0x40
					public object UserData; //Field offset: 0x48

					public ScriptableObjectData() { }

				}

				public Lazy<T[]> _items; //Field offset: 0x0

				public T[] Items
				{
					 get { } //Length: 60
				}

				public DebuggerProxy(NetworkArray<T> array) { }

				public T[] get_Items() { }

			}

			public Lazy<KeyValuePair<K, V>[]> _items; //Field offset: 0x0

			public KeyValuePair<K, V>[] Items
			{
				 get { } //Length: 60
			}

			public DebuggerProxy(NetworkDictionary<K, V> dict) { }

			public KeyValuePair<K, V>[] get_Items() { }

		}

		public Lazy<T[]> _items; //Field offset: 0x0

		public T[] Items
		{
			 get { } //Length: 60
		}

		public DebuggerProxy(NetworkLinkedList<T> list) { }

		public T[] get_Items() { }

	}

	private static readonly IEqualityComparer<PlayerRef> <Comparer>k__BackingField; //Field offset: 0x0
	private const int MASTER_CLIENT_RAW = null; //Field offset: 0x0
	private const uint SERIALIZATION_OFFSET = null; //Field offset: 0x0
	internal const int INVALID_RAW = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	internal int Raw; //Field offset: 0x0

	public int AsIndex
	{
		 get { } //Length: 12
	}

	public static IEqualityComparer<PlayerRef> Comparer
	{
		 get { } //Length: 88
	}

	public static PlayerRef InternalMasterClientIdentifier
	{
		 get { } //Length: 8
	}

	public static PlayerRef Invalid
	{
		 get { } //Length: 8
	}

	public bool IsInternalMasterClientIdentifier
	{
		 get { } //Length: 16
	}

	public bool IsInvalid
	{
		 get { } //Length: 92
	}

	public bool IsMasterClient
	{
		 get { } //Length: 92
	}

	public bool IsNone
	{
		 get { } //Length: 16
	}

	public bool IsRealPlayer
	{
		 get { } //Length: 16
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	public static PlayerRef MasterClient
	{
		 get { } //Length: 80
	}

	public static PlayerRef None
	{
		 get { } //Length: 8
	}

	public int PlayerId
	{
		 get { } //Length: 12
	}

	public int RawEncoded
	{
		 get { } //Length: 8
	}

	private static PlayerRef() { }

	public bool Equals(PlayerRef other) { }

	public override bool Equals(object obj) { }

	public static PlayerRef FromEncoded(int encoded) { }

	public static PlayerRef FromIndex(int index) { }

	public static PlayerRef FromRaw(int raw) { }

	public int get_AsIndex() { }

	public static IEqualityComparer<PlayerRef> get_Comparer() { }

	public static PlayerRef get_InternalMasterClientIdentifier() { }

	public static PlayerRef get_Invalid() { }

	public bool get_IsInternalMasterClientIdentifier() { }

	public bool get_IsInvalid() { }

	public bool get_IsMasterClient() { }

	public bool get_IsNone() { }

	public bool get_IsRealPlayer() { }

	public bool get_IsValid() { }

	public static PlayerRef get_MasterClient() { }

	public static PlayerRef get_None() { }

	public int get_PlayerId() { }

	public int get_RawEncoded() { }

	public override int GetHashCode() { }

	public static bool op_Equality(PlayerRef a, PlayerRef b) { }

	public static bool op_Inequality(PlayerRef a, PlayerRef b) { }

	public static PlayerRef Read(NetBitBuffer* buffer) { }

	public override string ToString() { }

	internal static bool TryRead(ReadBuffer buffer, out PlayerRef result) { }

	public static void Write(NetBitBuffer* buffer, PlayerRef playerRef) { }

	public static void Write(TSize* buffer, PlayerRef playerRef) { }

	internal static void Write(WriteBuffer buffer, PlayerRef value) { }

}

