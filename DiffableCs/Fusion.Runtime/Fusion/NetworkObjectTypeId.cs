namespace Fusion;

[InlineHelp]
[NetworkStructWeaved(2)]
public struct NetworkObjectTypeId : T, Action<SetFriendTagsResult>
{
	public sealed class EqualityComparer : Action<SearchItemsResponse>
	{

		public EqualityComparer() { }

		public bool Equals(NetworkObjectNestingKey x, NetworkObjectNestingKey y) { }

		public int GetHashCode(NetworkObjectNestingKey obj) { }

	}

	public const int ALIGNMENT = null; //Field offset: 0x0
	internal const int BYTE_OF__VALUE1 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__VALUE0 = null; //Field offset: 0x0
	internal const int BYTE_OF__VALUE0 = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private static readonly EqualityComparer <Comparer>k__BackingField; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__VALUE1 = null; //Field offset: 0x0
	private const ushort STRUCT_TYPE_PLAYERDATA = null; //Field offset: 0x0
	private const int SCENE_OBJECT_LOAD_ID_BITS = null; //Field offset: 0x0
	private const int SCENE_OBJECT_LOAD_ID_SHIFT = null; //Field offset: 0x0
	private const int SCENE_OBJECT_INDEX_MASK = null; //Field offset: 0x0
	private const int SCENE_OBJECT_INDEX_BITS = null; //Field offset: 0x0
	private const int SCENE_OBJECT_INDEX_SHIFT = null; //Field offset: 0x0
	private const int KIND_BITS = null; //Field offset: 0x0
	private const int KIND_MASK = null; //Field offset: 0x0
	public const int MAX_SCENE_OBJECT_INDEX = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	private uint _value0; //Field offset: 0x0
	private uint _value1; //Field offset: 0x4

	public uint AsCustom
	{
		[IsReadOnly]
		 get { } //Length: 276
	}

	public ushort AsInternalStructId
	{
		[IsReadOnly]
		 get { } //Length: 276
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"PrefabId", "Index"})]
	public ValueTuple<NetworkPrefabId, int> AsNestedPrefabId
	{
		[IsReadOnly]
		 get { } //Length: 324
	}

	public NetworkPrefabId AsPrefabId
	{
		[IsReadOnly]
		 get { } //Length: 272
	}

	public NetworkSceneObjectId AsSceneObjectId
	{
		[IsReadOnly]
		 get { } //Length: 328
	}

	public static EqualityComparer Comparer
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public bool IsCustom
	{
		[IsReadOnly]
		 get { } //Length: 128
	}

	public bool IsNone
	{
		[IsReadOnly]
		 get { } //Length: 96
	}

	public bool IsPrefab
	{
		[IsReadOnly]
		 get { } //Length: 104
	}

	public bool IsPrefabNestedObject
	{
		[IsReadOnly]
		 get { } //Length: 104
	}

	public bool IsSceneObject
	{
		[IsReadOnly]
		 get { } //Length: 128
	}

	public bool IsStruct
	{
		[IsReadOnly]
		 get { } //Length: 128
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 96
	}

	public NetworkTypeIdKind Kind
	{
		[IsReadOnly]
		 get { } //Length: 48
	}

	public static NetworkObjectTypeId PlayerData
	{
		 get { } //Length: 84
	}

	private static NetworkObjectTypeId() { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(NetworkObjectTypeId other) { }

	public static NetworkObjectTypeId FromCustom(uint raw) { }

	public static NetworkObjectTypeId FromPrefabId(NetworkPrefabId prefabId) { }

	public static NetworkObjectTypeId FromPrefabNestedObject(NetworkPrefabId prefabId, int index) { }

	public static NetworkObjectTypeId FromSceneObjectId(NetworkSceneObjectId sceneObjectId) { }

	public static NetworkObjectTypeId FromSceneRefAndObjectIndex(SceneRef sceneRef, int objIndex, NetworkSceneLoadId loadId = null) { }

	public static NetworkObjectTypeId FromStruct(ushort structId) { }

	[IsReadOnly]
	public uint get_AsCustom() { }

	[IsReadOnly]
	public ushort get_AsInternalStructId() { }

	[IsReadOnly]
	public ValueTuple<NetworkPrefabId, int> get_AsNestedPrefabId() { }

	[IsReadOnly]
	public NetworkPrefabId get_AsPrefabId() { }

	[IsReadOnly]
	public NetworkSceneObjectId get_AsSceneObjectId() { }

	[CompilerGenerated]
	public static EqualityComparer get_Comparer() { }

	[IsReadOnly]
	public bool get_IsCustom() { }

	[IsReadOnly]
	public bool get_IsNone() { }

	[IsReadOnly]
	public bool get_IsPrefab() { }

	[IsReadOnly]
	public bool get_IsPrefabNestedObject() { }

	[IsReadOnly]
	public bool get_IsSceneObject() { }

	[IsReadOnly]
	public bool get_IsStruct() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public NetworkTypeIdKind get_Kind() { }

	public static NetworkObjectTypeId get_PlayerData() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(NetworkObjectTypeId a, NetworkObjectTypeId b) { }

	public static NetworkObjectTypeId op_Implicit(NetworkPrefabId prefabId) { }

	public static bool op_Inequality(NetworkObjectTypeId a, NetworkObjectTypeId b) { }

	internal static NetworkObjectTypeId ReadInternal(NetBitBuffer* buffer, int blockSize) { }

	[IsReadOnly]
	public override string ToString() { }

	internal static void WriteInternal(NetworkObjectTypeId typeId, NetBitBuffer* buffer, int blockSize) { }

}

