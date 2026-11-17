namespace Fusion;

[NetworkStructWeaved(1)]
public struct PlayerRef : Action<Panel>, T
{
	internal class DebuggerProxy
	{
		internal class DebuggerProxy
		{
			internal class DebuggerProxy
			{
				[DebuggerDisplay("{UnityAssetGuid}-{UnityFileId} ({UnityAssetPath})")]
				public class ScriptableObjectData
				{
					public string UnityAssetPath; //Field offset: 0x10
					public string UnityAssetGuid; //Field offset: 0x18
					public long UnityFileId; //Field offset: 0x20
					public string Id; //Field offset: 0x28
					public string TypeName; //Field offset: 0x30
					public string Name; //Field offset: 0x38
					public string Data; //Field offset: 0x40
					[SerializeReference]
					public object UserData; //Field offset: 0x48

					public ScriptableObjectData() { }

				}

				[DebuggerBrowsable(0)]
				public Lazy<T[]> _items; //Field offset: 0x0

				[DebuggerBrowsable(3)]
				public T[] Items
				{
					 get { } //Length: 60
				}

				public DebuggerProxy(NetworkArray<T> array) { }

				public T[] get_Items() { }

			}

			[DebuggerBrowsable(0)]
			public Lazy<KeyValuePair<K, V>[]> _items; //Field offset: 0x0

			[DebuggerBrowsable(3)]
			public KeyValuePair<K, V>[] Items
			{
				 get { } //Length: 60
			}

			public DebuggerProxy(NetworkDictionary<K, V> dict) { }

			public KeyValuePair<K, V>[] get_Items() { }

		}

		[DebuggerBrowsable(0)]
		public Lazy<T[]> _items; //Field offset: 0x0

		[DebuggerBrowsable(3)]
		public T[] Items
		{
			 get { } //Length: 60
		}

		public DebuggerProxy(NetworkLinkedList<T> list) { }

		public T[] get_Items() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(0)]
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
		[IsReadOnly]
		 get { } //Length: 12
	}

	public static IEqualityComparer<PlayerRef> Comparer
	{
		[CompilerGenerated]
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
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsInvalid
	{
		[IsReadOnly]
		 get { } //Length: 92
	}

	[Obsolete]
	public bool IsMasterClient
	{
		[IsReadOnly]
		 get { } //Length: 92
	}

	public bool IsNone
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsRealPlayer
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	[Obsolete("Use InternalMasterClientIdentifier instead.")]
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
		[IsReadOnly]
		 get { } //Length: 12
	}

	public int RawEncoded
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	private static PlayerRef() { }

	[IsReadOnly]
	public bool Equals(PlayerRef other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static PlayerRef FromEncoded(int encoded) { }

	public static PlayerRef FromIndex(int index) { }

	public static PlayerRef FromRaw(int raw) { }

	[IsReadOnly]
	public int get_AsIndex() { }

	[CompilerGenerated]
	public static IEqualityComparer<PlayerRef> get_Comparer() { }

	public static PlayerRef get_InternalMasterClientIdentifier() { }

	public static PlayerRef get_Invalid() { }

	[IsReadOnly]
	public bool get_IsInternalMasterClientIdentifier() { }

	[IsReadOnly]
	public bool get_IsInvalid() { }

	[IsReadOnly]
	public bool get_IsMasterClient() { }

	[IsReadOnly]
	public bool get_IsNone() { }

	[IsReadOnly]
	public bool get_IsRealPlayer() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	public static PlayerRef get_MasterClient() { }

	public static PlayerRef get_None() { }

	[IsReadOnly]
	public int get_PlayerId() { }

	[IsReadOnly]
	public int get_RawEncoded() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(PlayerRef a, PlayerRef b) { }

	public static bool op_Inequality(PlayerRef a, PlayerRef b) { }

	public static PlayerRef Read(NetBitBuffer* buffer) { }

	[IsReadOnly]
	public override string ToString() { }

	internal static bool TryRead(ReadBuffer buffer, out PlayerRef result) { }

	public static void Write(NetBitBuffer* buffer, PlayerRef playerRef) { }

	public static void Write(T* buffer, PlayerRef playerRef) { }

	internal static void Write(WriteBuffer buffer, PlayerRef value) { }

}

