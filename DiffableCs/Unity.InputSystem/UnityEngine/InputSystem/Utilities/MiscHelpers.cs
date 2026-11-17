namespace UnityEngine.InputSystem.Utilities;

[Extension]
internal static class MiscHelpers
{
	public struct BitRegion
	{
		public uint bitOffset; //Field offset: 0x0
		public uint sizeInBits; //Field offset: 0x4

		public bool isEmpty
		{
			 get { } //Length: 16
		}

		public BitRegion(uint bitOffset, uint sizeInBits) { }

		public BitRegion(uint byteOffset, uint bitOffset, uint sizeInBits) { }

		public bool get_isEmpty() { }

		public BitRegion Overlap(BitRegion other) { }

	}


	[Extension]
	[IteratorStateMachine(typeof(<EveryNth>d__1`1))]
	public static IEnumerable<TValue> EveryNth(IEnumerable<TValue> enumerable, int n, int start = null) { }

	[Extension]
	public static TValue GetValueOrDefault(Dictionary<TKey, TValue> dictionary, TKey key) { }

	[Extension]
	public static int IndexOf(IEnumerable<TValue> enumerable, TValue value) { }

}

