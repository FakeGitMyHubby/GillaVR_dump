namespace Photon.Realtime;

public static class Extensions
{
	private static readonly List<object> keysWithNullValue; //Field offset: 0x0

	private static Extensions() { }

	public static bool Contains(int[] target, int nr) { }

	public static bool CustomPropKeyTypesValid(PhotonHashtable original, bool NullOrZeroAccepted = null) { }

	public static bool CustomPropKeyTypesValid(object[] array, bool NullOrZeroAccepted = null) { }

	public static int GetStableHashCode(string str) { }

	public static void Merge(PhotonHashtable target, PhotonHashtable addHash) { }

	public static void MergeStringKeys(PhotonHashtable target, PhotonHashtable addHash) { }

	public static void MergeValidCustomProperties(PhotonHashtable target, PhotonHashtable addHash) { }

	public static void StripKeysWithNullValues(PhotonHashtable original) { }

	public static string ToStringFull(PhotonHashtable origin) { }

	public static string ToStringFull(List<MessageType> data) { }

	public static string ToStringFull(byte[] list, int count = null) { }

	public static string ToStringFull(ArraySegment<byte> segment, int count = null) { }

	public static string ToStringFull(object[] data) { }

}

