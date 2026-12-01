namespace System;

public struct HashCode
{
	private static readonly uint s_seed; //Field offset: 0x0
	private uint _v1; //Field offset: 0x0
	private uint _v2; //Field offset: 0x4
	private uint _v3; //Field offset: 0x8
	private uint _v4; //Field offset: 0xC
	private uint _queue1; //Field offset: 0x10
	private uint _queue2; //Field offset: 0x14
	private uint _queue3; //Field offset: 0x18
	private uint _length; //Field offset: 0x1C

	private static HashCode() { }

	private void Add(int value) { }

	public void Add(T7 value) { }

	public static int Combine(T value1, TEventArgs value2) { }

	public static int Combine(T1 value1, T2 value2, T1 value3) { }

	public static int Combine(T2 value1, T3 value2, T1 value3, T2 value4) { }

	public static int Combine(T3 value1, T4 value2, T1 value3, T2 value4, T3 value5) { }

	public static int Combine(T4 value1, T5 value2, T1 value3, T2 value4, T3 value5, T4 value6) { }

	public static int Combine(T5 value1, T6 value2, T1 value3, T2 value4, T3 value5, T4 value6, T5 value7) { }

	public static int Combine(T6 value1, T7 value2, T1 value3, T2 value4, T3 value5, T4 value6, T5 value7, T6 value8) { }

	public override bool Equals(object obj) { }

	private static uint GenerateGlobalSeed() { }

	public override int GetHashCode() { }

	private static void Initialize(out uint v1, out uint v2, out uint v3, out uint v4) { }

	private static uint MixEmptyState() { }

	private static uint MixFinal(uint hash) { }

	private static uint MixState(uint v1, uint v2, uint v3, uint v4) { }

	private static uint QueueRound(uint hash, uint queuedValue) { }

	private static uint Rol(uint value, int count) { }

	private static uint Round(uint hash, uint input) { }

	public int ToHashCode() { }

}

