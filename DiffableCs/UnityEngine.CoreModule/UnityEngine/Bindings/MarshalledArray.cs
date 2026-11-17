namespace UnityEngine.Bindings;

[Il2CppEagerStaticClassConstruction]
[VisibleToOtherModules]
internal struct MarshalledArray
{
	internal struct TransformParallelForLoopStruct`1
	{
		internal static class BindingsMarshaller
		{

			public static nint ConvertToNative(CustomSampler customSampler) { }

		}

		public delegate ExecuteJobFunction
		{

			public ExecuteJobFunction(object object, nint method) { }

			public virtual void Invoke(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		private struct TransformJobData
		{
			public nint TransformAccessArray; //Field offset: 0x0
			public int IsReadOnly; //Field offset: 0x0

		}

		internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

		private static TransformParallelForLoopStruct`1() { }

		public static void Execute(ref T jobData, nint jobData2, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[BurstDiscard]
		internal static void Initialize() { }

	}

	internal void* data; //Field offset: 0x0
	internal int size; //Field offset: 0x8
	internal int capacity; //Field offset: 0xC
	internal DataOwner dataOwner; //Field offset: 0x10

	private MarshalledArray(void* data, int size, int capacity, DataOwner dataOwner) { }

	public static MarshalledArray CreateFromPinnedData(void* data, int size) { }

	internal void Free() { }

	private static string GetUnimplementedDataOwnerCaseMessage() { }

	[DoesNotReturn]
	public static void ThrowUnimplementedDataOwnerCase(DataOwner dataOwner) { }

	internal void UnmarshalBlittable(ref TCollectionAccessor collectionAccessor) { }

}

