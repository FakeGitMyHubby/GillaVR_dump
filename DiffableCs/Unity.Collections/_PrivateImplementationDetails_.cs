//Type is in global namespace

[CompilerGenerated]
internal sealed class <PrivateImplementationDetails>
{
	internal struct __StaticArrayInitTypeSize=132
	{

	}

	internal struct __StaticArrayInitTypeSize=16
	{

	}

	internal struct __StaticArrayInitTypeSize=19
	{

	}

	internal struct __StaticArrayInitTypeSize=192
	{

	}

	internal struct __StaticArrayInitTypeSize=64
	{

	}

	internal struct __StaticArrayInitTypeSize=7186
	{

	}

	[GenerateTestsForBurstCompatibility]
	public struct Reader
	{
		[NativeDisableUnsafePtrRestriction]
		internal Block m_BlockData; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		internal UnsafeStreamBlock* m_CurrentBlock; //Field offset: 0x20
		[NativeDisableUnsafePtrRestriction]
		internal byte* m_CurrentPtr; //Field offset: 0x28
		[NativeDisableUnsafePtrRestriction]
		internal byte* m_CurrentBlockEnd; //Field offset: 0x30
		internal int m_RemainingItemCount; //Field offset: 0x38
		internal int m_LastBlockSize; //Field offset: 0x3C

		public int ForEachCount
		{
			 get { } //Length: 36
		}

		public int RemainingItemCount
		{
			 get { } //Length: 8
		}

		public ReaderState State
		{
			 get { } //Length: 28
			 set { } //Length: 44
		}

		internal Reader(ref UnsafeStream stream) { }

		public int BeginForEachIndex(int foreachIndex) { }

		public int Count() { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		public int get_RemainingItemCount() { }

		public ReaderState get_State() { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T Peek() { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T Read() { }

		public byte* ReadUnsafePtr(int size) { }

		public void set_State(ReaderState value) { }

	}

	internal static readonly __StaticArrayInitTypeSize=192 2CF2F88BF9B71283059B6DF53E5BCDE20ADBFD9E8D6CE2C1AB106262BB283BED; //Field offset: 0x0 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=19 3A72416E6586931A938E29C5374BE0A3A0131A435F03EF9004D445BEEEAC9A53; //Field offset: 0xC0 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=16 451C4530BB265CF6C35BC171D098519CC5023A6589709BC7CB12FEB4C7BE8A28; //Field offset: 0xD3 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=64 8A02C3C3C2B87264D9B6FD861619DB3AB233620609546D53375074768B434BF6; //Field offset: 0xE3 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=14121 A1AF6154A7179C0B68B94DC22AC3E125AB29E8C1364362E5C2A893D335DEA519; //Field offset: 0x123 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=132 C5B28C80EA34FC8C647295EC0A815646F13B80B8FBE1723F5E30BF59E27938D0; //Field offset: 0x384C || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=7186 EDD1C38316EAE3B7DC5C73D5E249D817AB70C0CDC3EDF3B8191C2FA116355417; //Field offset: 0x38D0 || Has Field RVA (address hidden for diffability)

}

