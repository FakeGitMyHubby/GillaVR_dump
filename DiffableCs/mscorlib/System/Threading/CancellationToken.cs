namespace System.Threading;

[DebuggerDisplay("IsCancellationRequested = {IsCancellationRequested}")]
[IsReadOnly]
public struct CancellationToken
{
	private struct DecCalc
	{
		private struct Buf12
		{
			public uint U0; //Field offset: 0x0
			private ulong ulo64LE; //Field offset: 0x0
			public uint U1; //Field offset: 0x4
			private ulong uhigh64LE; //Field offset: 0x4
			public uint U2; //Field offset: 0x8

			public ulong High64
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			public ulong Low64
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			public ulong get_High64() { }

			public ulong get_Low64() { }

			public void set_High64(ulong value) { }

			public void set_Low64(ulong value) { }

		}

		private struct Buf16
		{
			public uint U0; //Field offset: 0x0
			private ulong ulo64LE; //Field offset: 0x0
			public uint U1; //Field offset: 0x4
			public uint U2; //Field offset: 0x8
			private ulong uhigh64LE; //Field offset: 0x8
			public uint U3; //Field offset: 0xC

			public ulong High64
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			public ulong Low64
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			public ulong get_High64() { }

			public ulong get_Low64() { }

			public void set_High64(ulong value) { }

			public void set_Low64(ulong value) { }

		}

		[Flags]
		internal enum DisplayNameFormat : int
		{
			Default = null,
			WANT_ASSEMBLY = null,
			NO_MODIFIERS = null,
		}

		private struct PowerOvfl
		{
			public readonly uint Hi; //Field offset: 0x0
			public readonly ulong MidLo; //Field offset: 0x8

			public PowerOvfl(uint hi, uint mid, uint lo) { }

		}

		internal enum RoundingMode : int
		{
			ToEven = null,
			AwayFromZero = null,
			Truncate = null,
			Floor = null,
			Ceiling = null,
		}

		private static readonly uint[] s_powers10; //Field offset: 0x0
		private static readonly ulong[] s_ulongPowers10; //Field offset: 0x8
		private static readonly double[] s_doublePowers10; //Field offset: 0x10
		private static readonly PowerOvfl[] PowerOvflValues; //Field offset: 0x18
		private uint uflags; //Field offset: 0x0
		private uint uhi; //Field offset: 0x4
		private uint ulo; //Field offset: 0x8
		private ulong ulomidLE; //Field offset: 0x8
		private uint umid; //Field offset: 0xC

		private uint High
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		private bool IsNegative
		{
			 get { } //Length: 12
		}

		private uint Low
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		private ulong Low64
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		private uint Mid
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		private static DecCalc() { }

		private static bool Add32To96(ref Buf12 bufNum, uint value) { }

		internal static void DecAddSub(ref DecCalc d1, ref DecCalc d2, bool sign) { }

		internal static uint DecDivMod1E9(ref DecCalc value) { }

		private static uint Div128By96(ref Buf16 bufNum, ref Buf12 bufDen) { }

		private static uint Div96By32(ref Buf12 bufNum, uint den) { }

		private static uint Div96By64(ref Buf12 bufNum, ulong den) { }

		private static bool Div96ByConst(ref ulong high64, ref uint low, uint pow) { }

		private static uint DivByConst(uint* result, uint hiRes, out uint quotient, out uint remainder, uint power) { }

		private uint get_High() { }

		private bool get_IsNegative() { }

		private uint get_Low() { }

		private ulong get_Low64() { }

		private uint get_Mid() { }

		private static uint GetExponent(double d) { }

		private static uint GetExponent(float f) { }

		internal static int GetHashCode(in decimal d) { }

		private static uint IncreaseScale(ref Buf12 bufNum, uint power) { }

		private static void IncreaseScale64(ref Buf12 bufNum, uint power) { }

		internal static void InternalRound(ref DecCalc d, uint scale, RoundingMode mode) { }

		private static int LeadingZeroCount(uint value) { }

		private static int OverflowUnscale(ref Buf12 bufQuo, int scale, bool sticky) { }

		private static int ScaleResult(Buf24* bufRes, uint hiRes, int scale) { }

		private static int SearchScale(ref Buf12 bufQuo, int scale) { }

		private void set_High(uint value) { }

		private void set_Low(uint value) { }

		private void set_Low64(ulong value) { }

		private void set_Mid(uint value) { }

		private static ulong UInt32x32To64(uint a, uint b) { }

		private static void UInt64x64To128(ulong a, ulong b, ref DecCalc result) { }

		private static void Unscale(ref uint low, ref ulong high64, ref int scale) { }

		internal static int VarDecCmp(in decimal d1, in decimal d2) { }

		private static int VarDecCmpSub(in decimal d1, in decimal d2) { }

		internal static void VarDecDiv(ref DecCalc d1, ref DecCalc d2) { }

		internal static void VarDecFromR4(float input, out DecCalc result) { }

		internal static void VarDecFromR8(double input, out DecCalc result) { }

		internal static void VarDecMul(ref DecCalc d1, ref DecCalc d2) { }

		internal static float VarR4FromDec(in decimal value) { }

		internal static double VarR8FromDec(in decimal value) { }

	}

	private static readonly Action<object> s_actionToActionObjShunt; //Field offset: 0x0
	private readonly CancellationTokenSource _source; //Field offset: 0x0

	public bool CanBeCanceled
	{
		 get { } //Length: 16
	}

	public bool IsCancellationRequested
	{
		 get { } //Length: 44
	}

	public static CancellationToken None
	{
		 get { } //Length: 8
	}

	private static CancellationToken() { }

	internal CancellationToken(CancellationTokenSource source) { }

	public CancellationToken(bool canceled) { }

	public override bool Equals(object other) { }

	public bool Equals(CancellationToken other) { }

	public bool get_CanBeCanceled() { }

	public bool get_IsCancellationRequested() { }

	public static CancellationToken get_None() { }

	public override int GetHashCode() { }

	internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<object> callback, object state) { }

	public static bool op_Equality(CancellationToken left, CancellationToken right) { }

	public static bool op_Inequality(CancellationToken left, CancellationToken right) { }

	public CancellationTokenRegistration Register(Action<object> callback, object state) { }

	public CancellationTokenRegistration Register(Action callback) { }

	public CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext, bool useExecutionContext) { }

	public void ThrowIfCancellationRequested() { }

	private void ThrowOperationCanceledException() { }

}

