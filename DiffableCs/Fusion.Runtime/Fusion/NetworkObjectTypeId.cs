namespace Fusion;

public struct NetworkObjectTypeId : IStyleValue<Cursor>, T
{
	public sealed class EqualityComparer : T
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
		 get { } //Length: 276
	}

	public ushort AsInternalStructId
	{
		 get { } //Length: 276
	}

	public ValueTuple<NetworkPrefabId, int> AsNestedPrefabId
	{
		 get { } //Length: 324
	}

	public NetworkPrefabId AsPrefabId
	{
		 get { } //Length: 272
	}

	public NetworkSceneObjectId AsSceneObjectId
	{
		 get { } //Length: 328
	}

	public static EqualityComparer Comparer
	{
		 get { } //Length: 88
	}

	public bool IsCustom
	{
		 get { } //Length: 128
	}

	public bool IsNone
	{
		 get { } //Length: 96
	}

	public bool IsPrefab
	{
		 get { } //Length: 104
	}

	public bool IsPrefabNestedObject
	{
		 get { } //Length: 104
	}

	public bool IsSceneObject
	{
		 get { } //Length: 128
	}

	public bool IsStruct
	{
		 get { } //Length: 128
	}

	public bool IsValid
	{
		 get { } //Length: 96
	}

	public NetworkTypeIdKind Kind
	{
		 get { } //Length: 48
	}

	public static NetworkObjectTypeId PlayerData
	{
		 get { } //Length: 84
	}

	private static NetworkObjectTypeId() { }

	public override bool Equals(object obj) { }

	public bool Equals(NetworkObjectTypeId other) { }

	public static NetworkObjectTypeId FromCustom(uint raw) { }

	public static NetworkObjectTypeId FromPrefabId(NetworkPrefabId prefabId) { }

	public static NetworkObjectTypeId FromPrefabNestedObject(NetworkPrefabId prefabId, int index) { }

	public static NetworkObjectTypeId FromSceneObjectId(NetworkSceneObjectId sceneObjectId) { }

	public static NetworkObjectTypeId FromSceneRefAndObjectIndex(SceneRef sceneRef, int objIndex, NetworkSceneLoadId loadId = null) { }

	public static NetworkObjectTypeId FromStruct(ushort structId) { }

	public uint get_AsCustom() { }

	public ushort get_AsInternalStructId() { }

	public ValueTuple<NetworkPrefabId, int> get_AsNestedPrefabId() { }

	public NetworkPrefabId get_AsPrefabId() { }

	public NetworkSceneObjectId get_AsSceneObjectId() { }

	public static EqualityComparer get_Comparer() { }

	public bool get_IsCustom() { }

	public bool get_IsNone() { }

	public bool get_IsPrefab() { }

	public bool get_IsPrefabNestedObject() { }

	public bool get_IsSceneObject() { }

	public bool get_IsStruct() { }

	public bool get_IsValid() { }

	public NetworkTypeIdKind get_Kind() { }

	public static NetworkObjectTypeId get_PlayerData() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkObjectTypeId a, NetworkObjectTypeId b) { }

	public static NetworkObjectTypeId op_Implicit(NetworkPrefabId prefabId) { }

	public static bool op_Inequality(NetworkObjectTypeId a, NetworkObjectTypeId b) { }

	internal static NetworkObjectTypeId ReadInternal(NetBitBuffer* buffer, int blockSize) { }

	public override string ToString() { }

	internal static void WriteInternal(NetworkObjectTypeId typeId, NetBitBuffer* buffer, int blockSize) { }

}

