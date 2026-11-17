namespace UnityEngine.Rendering;

[NativeHeader("Modules/Terrain/Public/SpeedTreeWind.h")]
[UsedByNativeCode]
internal struct SpeedTreeWindParamsBufferIterator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public Terrain t; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal bool <CollectTerrains>b__0(Terrain x) { }

	}

	public nint bufferPtr; //Field offset: 0x0
	[FixedBuffer(typeof(int), 16)]
	public <uintParamOffsets>e__FixedBuffer uintParamOffsets; //Field offset: 0x8
	public int uintStride; //Field offset: 0x48
	public int elementOffset; //Field offset: 0x4C
	public int elementsCount; //Field offset: 0x50

}

