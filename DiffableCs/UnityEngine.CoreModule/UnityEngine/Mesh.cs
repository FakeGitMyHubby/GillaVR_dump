namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[RequiredByNativeCode]
public sealed class Mesh : Object
{
	internal static class BindingsMarshaller
	{

		public static GraphicsBuffer ConvertToManaged(nint ptr) { }

		public static nint ConvertToNative(GraphicsBuffer graphicsBuffer) { }

	}

	[UsedByNativeCode]
	public struct LodSelectionCurve
	{
		[SerializeField]
		private float m_LodSlope; //Field offset: 0x0
		[SerializeField]
		private float m_LodBias; //Field offset: 0x4

		public float lodBias
		{
			 get { } //Length: 8
		}

		public float lodSlope
		{
			 get { } //Length: 8
		}

		public float get_lodBias() { }

		public float get_lodSlope() { }

	}


	public int bindposeCount
	{
		 get { } //Length: 120
	}

	[NativeName("BindPosesFromScript")]
	public Matrix4x4[] bindposes
	{
		 get { } //Length: 376
		 set { } //Length: 252
	}

	public int blendShapeCount
	{
		[NativeMethod(Name = "GetBlendShapeChannelCount")]
		 get { } //Length: 120
	}

	public BoneWeight[] boneWeights
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Bounds bounds
	{
		 get { } //Length: 164
		 set { } //Length: 128
	}

	internal bool canAccess
	{
		[NativeMethod("CanAccessFromScript")]
		 get { } //Length: 120
	}

	public Color[] colors
	{
		 get { } //Length: 76
		 set { } //Length: 96
	}

	public Color32[] colors32
	{
		 get { } //Length: 84
		 set { } //Length: 104
	}

	public Target indexBufferTarget
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public IndexFormat indexFormat
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool isReadable
	{
		[NativeMethod("GetIsReadable")]
		 get { } //Length: 120
	}

	public int lodCount
	{
		 get { } //Length: 4
	}

	public Vector3[] normals
	{
		 get { } //Length: 76
		 set { } //Length: 96
	}

	public int subMeshCount
	{
		[NativeMethod(Name = "GetSubMeshCount")]
		 get { } //Length: 120
		[FreeFunction(Name = "MeshScripting::SetSubMeshCount", HasExplicitThis = True)]
		 set { } //Length: 128
	}

	public Vector4[] tangents
	{
		 get { } //Length: 76
		 set { } //Length: 96
	}

	public int[] triangles
	{
		 get { } //Length: 168
		 set { } //Length: 200
	}

	public Vector2[] uv
	{
		 get { } //Length: 76
		 set { } //Length: 96
	}

	public Vector2[] uv2
	{
		 get { } //Length: 76
		 set { } //Length: 96
	}

	public Target vertexBufferTarget
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int vertexCount
	{
		[NativeMethod("GetVertexCount")]
		 get { } //Length: 120
	}

	public Vector3[] vertices
	{
		 get { } //Length: 76
		 set { } //Length: 96
	}

	[RequiredByNativeCode]
	public Mesh() { }

	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles) { }

	private bool CheckCanAccessSubmeshIndices(int submesh) { }

	private bool CheckCanAccessSubmeshTriangles(int submesh) { }

	private void CheckIndicesArrayRange(int valuesLength, int start, int length) { }

	[ExcludeFromDocs]
	public void Clear() { }

	[NativeMethod("Clear")]
	private void ClearImpl(bool keepVertexLayout) { }

	private static void ClearImpl_Injected(nint _unity_self, bool keepVertexLayout) { }

	internal static int DefaultDimensionForChannel(VertexAttribute channel) { }

	public int get_bindposeCount() { }

	private static int get_bindposeCount_Injected(nint _unity_self) { }

	public Matrix4x4[] get_bindposes() { }

	private static void get_bindposes_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	[NativeMethod(Name = "GetBlendShapeChannelCount")]
	public int get_blendShapeCount() { }

	private static int get_blendShapeCount_Injected(nint _unity_self) { }

	public BoneWeight[] get_boneWeights() { }

	public Bounds get_bounds() { }

	private static void get_bounds_Injected(nint _unity_self, out Bounds ret) { }

	[NativeMethod("CanAccessFromScript")]
	internal bool get_canAccess() { }

	private static bool get_canAccess_Injected(nint _unity_self) { }

	public Color[] get_colors() { }

	public Color32[] get_colors32() { }

	public Target get_indexBufferTarget() { }

	private static Target get_indexBufferTarget_Injected(nint _unity_self) { }

	public IndexFormat get_indexFormat() { }

	private static IndexFormat get_indexFormat_Injected(nint _unity_self) { }

	[NativeMethod("GetIsReadable")]
	public bool get_isReadable() { }

	private static bool get_isReadable_Injected(nint _unity_self) { }

	public int get_lodCount() { }

	public Vector3[] get_normals() { }

	[NativeMethod(Name = "GetSubMeshCount")]
	public int get_subMeshCount() { }

	private static int get_subMeshCount_Injected(nint _unity_self) { }

	public Vector4[] get_tangents() { }

	public int[] get_triangles() { }

	public Vector2[] get_uv() { }

	public Vector2[] get_uv2() { }

	public Target get_vertexBufferTarget() { }

	private static Target get_vertexBufferTarget_Injected(nint _unity_self) { }

	[NativeMethod("GetVertexCount")]
	public int get_vertexCount() { }

	private static int get_vertexCount_Injected(nint _unity_self) { }

	public Vector3[] get_vertices() { }

	public NativeArray<BoneWeight1> GetAllBoneWeights() { }

	[FreeFunction(Name = "MeshScripting::GetAllBoneWeightsArray", HasExplicitThis = True)]
	private nint GetAllBoneWeightsArray() { }

	private static nint GetAllBoneWeightsArray_Injected(nint _unity_self) { }

	[FreeFunction(Name = "MeshScripting::GetAllBoneWeightsArraySize", HasExplicitThis = True)]
	private int GetAllBoneWeightsArraySize() { }

	private static int GetAllBoneWeightsArraySize_Injected(nint _unity_self) { }

	private T[] GetAllocArrayFromChannel(VertexAttribute channel) { }

	private T[] GetAllocArrayFromChannel(VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[FreeFunction(Name = "AllocExtractMeshComponentFromScript", HasExplicitThis = True)]
	private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	private static Array GetAllocArrayFromChannelImpl_Injected(nint _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[FreeFunction(Name = "ExtractMeshComponentFromScript", HasExplicitThis = True)]
	private void GetArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Span<byte> values) { }

	private static void GetArrayFromChannelImpl_Injected(nint _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim, ref ManagedSpanWrapper values) { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeFrameCount", HasExplicitThis = True, ThrowsException = True)]
	public int GetBlendShapeFrameCount(int shapeIndex) { }

	private static int GetBlendShapeFrameCount_Injected(nint _unity_self, int shapeIndex) { }

	[FreeFunction(Name = "GetBlendShapeFrameVerticesFromScript", HasExplicitThis = True, ThrowsException = True)]
	public void GetBlendShapeFrameVertices(int shapeIndex, int frameIndex, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents) { }

	private static void GetBlendShapeFrameVertices_Injected(nint _unity_self, int shapeIndex, int frameIndex, ref ManagedSpanWrapper deltaVertices, ref ManagedSpanWrapper deltaNormals, ref ManagedSpanWrapper deltaTangents) { }

	[FreeFunction(Name = "MeshScripting::GetBlendShapeIndex", HasExplicitThis = True, ThrowsException = True)]
	public int GetBlendShapeIndex(string blendShapeName) { }

	private static int GetBlendShapeIndex_Injected(nint _unity_self, ref ManagedSpanWrapper blendShapeName) { }

	[FreeFunction(Name = "MeshScripting::GetBoneWeights", HasExplicitThis = True)]
	private BoneWeight[] GetBoneWeightsImpl() { }

	private static void GetBoneWeightsImpl_Injected(nint _unity_self, out BlittableArrayWrapper ret) { }

	public GraphicsBuffer GetIndexBuffer() { }

	[FreeFunction(Name = "MeshScripting::GetIndexBufferPtr", HasExplicitThis = True, ThrowsException = True)]
	private GraphicsBuffer GetIndexBufferImpl() { }

	private static nint GetIndexBufferImpl_Injected(nint _unity_self) { }

	public uint GetIndexCount(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetIndexCount", HasExplicitThis = True)]
	private uint GetIndexCountImpl(int submesh, int meshlod) { }

	private static uint GetIndexCountImpl_Injected(nint _unity_self, int submesh, int meshlod) { }

	public int[] GetIndices(int submesh, int meshLod, bool applyBaseVertex = null) { }

	[ExcludeFromDocs]
	public int[] GetIndices(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetIndices", HasExplicitThis = True)]
	private int[] GetIndicesImpl(int submesh, bool applyBaseVertex, int meshlod) { }

	private static void GetIndicesImpl_Injected(nint _unity_self, int submesh, bool applyBaseVertex, int meshlod, out BlittableArrayWrapper ret) { }

	private void GetListForChannel(List<T> buffer, int capacity, VertexAttribute channel, int dim) { }

	private void GetListForChannel(List<T> buffer, int capacity, VertexAttribute channel, int dim, VertexAttributeFormat channelType) { }

	[FreeFunction("MeshScripting::GetLodCount", HasExplicitThis = True)]
	private int GetLodCount() { }

	private static int GetLodCount_Injected(nint _unity_self) { }

	public void GetNormals(List<Vector3> normals) { }

	[FreeFunction("MeshScripting::GetSubMesh", HasExplicitThis = True, ThrowsException = True)]
	public SubMeshDescriptor GetSubMesh(int index) { }

	private static void GetSubMesh_Injected(nint _unity_self, int index, out SubMeshDescriptor ret) { }

	public MeshTopology GetTopology(int submesh) { }

	[FreeFunction(Name = "MeshScripting::GetPrimitiveType", HasExplicitThis = True)]
	private MeshTopology GetTopologyImpl(int submesh) { }

	private static MeshTopology GetTopologyImpl_Injected(nint _unity_self, int submesh) { }

	public int[] GetTriangles(int submesh) { }

	public int[] GetTriangles(int submesh, int meshLod, bool applyBaseVertex) { }

	public void GetTriangles(List<int> triangles, int submesh) { }

	public void GetTriangles(List<int> triangles, int submesh, int meshLod, bool applyBaseVertex = null) { }

	public int[] GetTriangles(int submesh, bool applyBaseVertex) { }

	[FreeFunction(Name = "MeshScripting::GetTrianglesCount", HasExplicitThis = True)]
	private uint GetTrianglesCountImpl(int submesh, int meshlod) { }

	private static uint GetTrianglesCountImpl_Injected(nint _unity_self, int submesh, int meshlod) { }

	[FreeFunction(Name = "MeshScripting::GetTriangles", HasExplicitThis = True)]
	private int[] GetTrianglesImpl(int submesh, bool applyBaseVertex, int meshlod) { }

	private static void GetTrianglesImpl_Injected(nint _unity_self, int submesh, bool applyBaseVertex, int meshlod, out BlittableArrayWrapper ret) { }

	[FreeFunction(Name = "MeshScripting::ExtractTrianglesToArray", HasExplicitThis = True)]
	private void GetTrianglesNonAllocImpl(out int[] values, int submesh, bool applyBaseVertex, int meshlod) { }

	private static void GetTrianglesNonAllocImpl_Injected(nint _unity_self, out BlittableArrayWrapper values, int submesh, bool applyBaseVertex, int meshlod) { }

	internal static VertexAttribute GetUVChannel(int uvIndex) { }

	public void GetUVs(int channel, List<Vector2> uvs) { }

	public void GetUVs(int channel, List<Vector4> uvs) { }

	private void GetUVsImpl(int uvIndex, List<T> uvs, int dim) { }

	[FreeFunction(Name = "MeshScripting::GetChannelDimension", HasExplicitThis = True)]
	public int GetVertexAttributeDimension(VertexAttribute attr) { }

	private static int GetVertexAttributeDimension_Injected(nint _unity_self, VertexAttribute attr) { }

	[FreeFunction(Name = "MeshScripting::GetChannelFormat", HasExplicitThis = True)]
	public VertexAttributeFormat GetVertexAttributeFormat(VertexAttribute attr) { }

	private static VertexAttributeFormat GetVertexAttributeFormat_Injected(nint _unity_self, VertexAttribute attr) { }

	[FreeFunction(Name = "MeshScripting::GetChannelOffset", HasExplicitThis = True)]
	public int GetVertexAttributeOffset(VertexAttribute attr) { }

	private static int GetVertexAttributeOffset_Injected(nint _unity_self, VertexAttribute attr) { }

	public VertexAttributeDescriptor[] GetVertexAttributes() { }

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesAlloc", HasExplicitThis = True)]
	private Array GetVertexAttributesAlloc() { }

	private static Array GetVertexAttributesAlloc_Injected(nint _unity_self) { }

	[FreeFunction(Name = "MeshScripting::GetChannelStream", HasExplicitThis = True)]
	public int GetVertexAttributeStream(VertexAttribute attr) { }

	private static int GetVertexAttributeStream_Injected(nint _unity_self, VertexAttribute attr) { }

	public GraphicsBuffer GetVertexBuffer(int index) { }

	[FreeFunction(Name = "MeshScripting::GetVertexBufferPtr", HasExplicitThis = True, ThrowsException = True)]
	private GraphicsBuffer GetVertexBufferImpl(int index) { }

	private static nint GetVertexBufferImpl_Injected(nint _unity_self, int index) { }

	[FreeFunction(Name = "MeshScripting::GetVertexBufferStride", HasExplicitThis = True)]
	public int GetVertexBufferStride(int stream) { }

	private static int GetVertexBufferStride_Injected(nint _unity_self, int stream) { }

	public void GetVertices(List<Vector3> vertices) { }

	[FreeFunction(Name = "MeshScripting::HasChannel", HasExplicitThis = True)]
	public bool HasVertexAttribute(VertexAttribute attr) { }

	private static bool HasVertexAttribute_Injected(nint _unity_self, VertexAttribute attr) { }

	[FreeFunction("MeshScripting::CreateMesh")]
	private static void Internal_Create(Mesh mono) { }

	[FreeFunction(Name = "MeshScripting::InternalSetIndexBufferDataFromArray", HasExplicitThis = True, ThrowsException = True)]
	private void InternalSetIndexBufferDataFromArray(Span<byte> data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	private static void InternalSetIndexBufferDataFromArray_Injected(nint _unity_self, ref ManagedSpanWrapper data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "MeshScripting::InternalSetVertexBufferDataFromArray", HasExplicitThis = True)]
	private void InternalSetVertexBufferDataFromArray(int stream, Span<byte> data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	private static void InternalSetVertexBufferDataFromArray_Injected(nint _unity_self, int stream, ref ManagedSpanWrapper data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags) { }

	public void MarkDynamic() { }

	[NativeMethod("MarkDynamic")]
	private void MarkDynamicImpl() { }

	private static void MarkDynamicImpl_Injected(nint _unity_self) { }

	[FreeFunction(Name = "MeshScripting::PrintErrorCantAccessChannel", HasExplicitThis = True)]
	private void PrintErrorCantAccessChannel(VertexAttribute ch) { }

	private static void PrintErrorCantAccessChannel_Injected(nint _unity_self, VertexAttribute ch) { }

	private void PrintErrorCantAccessIndices() { }

	public void RecalculateBounds(MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void RecalculateBounds() { }

	[NativeMethod("RecalculateBounds")]
	private void RecalculateBoundsImpl(MeshUpdateFlags flags) { }

	private static void RecalculateBoundsImpl_Injected(nint _unity_self, MeshUpdateFlags flags) { }

	public void RecalculateNormals(MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void RecalculateNormals() { }

	[NativeMethod("RecalculateNormals")]
	private void RecalculateNormalsImpl(MeshUpdateFlags flags) { }

	private static void RecalculateNormalsImpl_Injected(nint _unity_self, MeshUpdateFlags flags) { }

	public void set_bindposes(Matrix4x4[] value) { }

	private static void set_bindposes_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public void set_boneWeights(BoneWeight[] value) { }

	public void set_bounds(Bounds value) { }

	private static void set_bounds_Injected(nint _unity_self, in Bounds value) { }

	public void set_colors(Color[] value) { }

	public void set_colors32(Color32[] value) { }

	public void set_indexBufferTarget(Target value) { }

	private static void set_indexBufferTarget_Injected(nint _unity_self, Target value) { }

	public void set_indexFormat(IndexFormat value) { }

	private static void set_indexFormat_Injected(nint _unity_self, IndexFormat value) { }

	public void set_normals(Vector3[] value) { }

	[FreeFunction(Name = "MeshScripting::SetSubMeshCount", HasExplicitThis = True)]
	public void set_subMeshCount(int value) { }

	private static void set_subMeshCount_Injected(nint _unity_self, int value) { }

	public void set_tangents(Vector4[] value) { }

	public void set_triangles(int[] value) { }

	public void set_uv(Vector2[] value) { }

	public void set_uv2(Vector2[] value) { }

	public void set_vertexBufferTarget(Target value) { }

	private static void set_vertexBufferTarget_Injected(nint _unity_self, Target value) { }

	public void set_vertices(Vector3[] value) { }

	private void SetArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values, MeshUpdateFlags flags = null) { }

	private void SetArrayForChannel(VertexAttribute channel, T[] values, MeshUpdateFlags flags = null) { }

	[FreeFunction(Name = "SetMeshComponentFromSpanFromScript", HasExplicitThis = True)]
	private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Span<byte> values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	private static void SetArrayForChannelImpl_Injected(nint _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim, ref ManagedSpanWrapper values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "MeshScripting::SetBoneWeights", HasExplicitThis = True)]
	private void SetBoneWeightsImpl(BoneWeight[] weights) { }

	private static void SetBoneWeightsImpl_Injected(nint _unity_self, ref ManagedSpanWrapper weights) { }

	[ExcludeFromDocs]
	public void SetColors(List<Color> inColors, int start, int length) { }

	public void SetColors(List<Color> inColors, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetColors(Color[] inColors, int start, int length) { }

	public void SetColors(List<Color> inColors) { }

	public void SetColors(List<Color32> inColors, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetColors(List<Color32> inColors, int start, int length) { }

	public void SetColors(List<Color32> inColors) { }

	public void SetColors(Color[] inColors, int start, int length, MeshUpdateFlags flags) { }

	public void SetColors(Color[] inColors) { }

	public void SetIndexBufferData(T[] data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = null) { }

	[FreeFunction(Name = "MeshScripting::SetIndexBufferParams", HasExplicitThis = True, ThrowsException = True)]
	public void SetIndexBufferParams(int indexCount, IndexFormat format) { }

	private static void SetIndexBufferParams_Injected(nint _unity_self, int indexCount, IndexFormat format) { }

	public void SetIndices(List<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(List<int> indices, MeshTopology topology, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(ushort[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(ushort[] indices, MeshTopology topology, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, int meshLod, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(List<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, int meshLod, bool calculateBounds = null, int baseVertex = null) { }

	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) { }

	public void SetIndices(ushort[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, int meshLod, bool calculateBounds = null, int baseVertex = null) { }

	[ExcludeFromDocs]
	public void SetIndices(int[] indices, MeshTopology topology, int submesh) { }

	[ExcludeFromDocs]
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds) { }

	[FreeFunction(Name = "SetMeshIndicesFromScript", HasExplicitThis = True, ThrowsException = True)]
	private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Span<byte> indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex, int meshlod) { }

	private static void SetIndicesImpl_Injected(nint _unity_self, int submesh, MeshTopology topology, IndexFormat indicesFormat, ref ManagedSpanWrapper indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex, int meshlod) { }

	private void SetListForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length, MeshUpdateFlags flags) { }

	private void SetListForChannel(VertexAttribute channel, List<T> values, int start, int length, MeshUpdateFlags flags) { }

	[FreeFunction(Name = "SetMeshComponentFromNativeArrayFromScript", HasExplicitThis = True)]
	private void SetNativeArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, nint values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	private static void SetNativeArrayForChannelImpl_Injected(nint _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim, nint values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	public void SetNormals(NativeArray<T> inNormals, int start, int length, MeshUpdateFlags flags) { }

	public void SetNormals(List<Vector3> inNormals, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetNormals(NativeArray<T> inNormals, int start, int length) { }

	public void SetNormals(NativeArray<T> inNormals) { }

	public void SetNormals(Vector3[] inNormals, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetNormals(Vector3[] inNormals, int start, int length) { }

	public void SetNormals(List<Vector3> inNormals) { }

	public void SetNormals(Vector3[] inNormals) { }

	[ExcludeFromDocs]
	public void SetNormals(List<Vector3> inNormals, int start, int length) { }

	private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Span<byte> values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	private void SetSizedNativeArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, nint values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[FreeFunction("MeshScripting::SetSubMesh", HasExplicitThis = True, ThrowsException = True)]
	public void SetSubMesh(int index, SubMeshDescriptor desc, MeshUpdateFlags flags = null) { }

	private static void SetSubMesh_Injected(nint _unity_self, int index, in SubMeshDescriptor desc, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetTangents(Vector4[] inTangents, int start, int length) { }

	public void SetTangents(Vector4[] inTangents, int start, int length, MeshUpdateFlags flags) { }

	public void SetTangents(List<Vector4> inTangents, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetTangents(List<Vector4> inTangents, int start, int length) { }

	public void SetTangents(Vector4[] inTangents) { }

	public void SetTangents(List<Vector4> inTangents) { }

	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds, int baseVertex) { }

	[ExcludeFromDocs]
	public void SetTriangles(List<int> triangles, int submesh) { }

	public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, int meshLod, bool calculateBounds = null, int baseVertex = null) { }

	public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds, int baseVertex) { }

	public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, int meshLod, bool calculateBounds = null, int baseVertex = null) { }

	[ExcludeFromDocs]
	public void SetTriangles(int[] triangles, int submesh) { }

	public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = null, int baseVertex = null) { }

	private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, T[] triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex, int meshLod) { }

	public void SetUVs(int channel, Vector3[] uvs) { }

	public void SetUVs(int channel, Vector4[] uvs) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector2[] uvs, int start, int length) { }

	public void SetUVs(int channel, Vector2[] uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector3[] uvs, int start, int length) { }

	public void SetUVs(int channel, List<Vector3> uvs, int start, int length, MeshUpdateFlags flags) { }

	public void SetUVs(int channel, List<Vector2> uvs) { }

	public void SetUVs(int channel, List<Vector3> uvs) { }

	public void SetUVs(int channel, List<Vector4> uvs) { }

	public void SetUVs(int channel, Vector3[] uvs, int start, int length, MeshUpdateFlags flags) { }

	public void SetUVs(int channel, List<Vector4> uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector2> uvs, int start, int length) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length) { }

	public void SetUVs(int channel, Vector2[] uvs) { }

	public void SetUVs(int channel, List<Vector2> uvs, int start, int length, MeshUpdateFlags flags) { }

	public void SetUVs(int channel, Vector4[] uvs, int start, int length, MeshUpdateFlags flags) { }

	public void SetUVs(int channel, NativeArray<T> uvs) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, NativeArray<T> uvs, int start, int length) { }

	public void SetUVs(int channel, NativeArray<T> uvs, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector4[] uvs, int start, int length) { }

	private void SetUvsImpl(int uvIndex, int dim, List<T> uvs, int start, int length, MeshUpdateFlags flags) { }

	private void SetUvsImpl(int uvIndex, int dim, T[] uvs, int arrayStart, int arraySize, MeshUpdateFlags flags) { }

	public void SetVertexBufferData(T[] data, int dataStart, int meshBufferStart, int count, int stream = null, MeshUpdateFlags flags = null) { }

	public void SetVertexBufferParams(int vertexCount, VertexAttributeDescriptor[] attributes) { }

	[FreeFunction(Name = "MeshScripting::SetVertexBufferParamsFromArray", HasExplicitThis = True, ThrowsException = True)]
	private void SetVertexBufferParamsFromArray(int vertexCount, VertexAttributeDescriptor[] attributes) { }

	private static void SetVertexBufferParamsFromArray_Injected(nint _unity_self, int vertexCount, ref ManagedSpanWrapper attributes) { }

	public void SetVertices(List<Vector3> inVertices, int start, int length, MeshUpdateFlags flags) { }

	public void SetVertices(List<Vector3> inVertices) { }

	public void SetVertices(NativeArray<T> inVertices, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetVertices(NativeArray<T> inVertices, int start, int length) { }

	public void SetVertices(NativeArray<T> inVertices) { }

	[ExcludeFromDocs]
	public void SetVertices(Vector3[] inVertices, int start, int length) { }

	public void SetVertices(Vector3[] inVertices, int start, int length, MeshUpdateFlags flags) { }

	[ExcludeFromDocs]
	public void SetVertices(List<Vector3> inVertices, int start, int length) { }

	public void SetVertices(Vector3[] inVertices) { }

	public void UploadMeshData(bool markNoLongerReadable) { }

	[NativeMethod("UploadMeshData")]
	private void UploadMeshDataImpl(bool markNoLongerReadable) { }

	private static void UploadMeshDataImpl_Injected(nint _unity_self, bool markNoLongerReadable) { }

}

