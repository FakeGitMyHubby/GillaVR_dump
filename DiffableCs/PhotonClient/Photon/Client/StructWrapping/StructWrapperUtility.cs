namespace Photon.Client.StructWrapping;

public static class StructWrapperUtility
{

	public static void BoxAll(PhotonHashtable table, bool recursive = null) { }

	public static T DisconnectPooling(T table) { }

	public static T Get(PhotonHashtable table, byte key) { }

	public static T Get(object obj) { }

	public static Type GetWrappedType(object obj) { }

	public static bool IsType(object obj) { }

	public static List<object> ReleaseAllWrappers(List<object> collection) { }

	public static object[] ReleaseAllWrappers(object[] collection) { }

	public static PhotonHashtable ReleaseAllWrappers(PhotonHashtable table) { }

	public static bool TryGetValue(PhotonHashtable table, byte key, out T value) { }

	public static bool TryGetValue(PhotonHashtable table, object key, out T value) { }

	public static bool TryUnwrapValue(PhotonHashtable table, byte key, out T value) { }

	public static bool TryUnwrapValue(PhotonHashtable table, object key, out T value) { }

	public static T Unwrap(PhotonHashtable table, byte key) { }

	public static T Unwrap(object obj) { }

	public static T Unwrap(PhotonHashtable table, object key) { }

	public static StructWrapper<byte> Wrap(byte value) { }

	public static StructWrapper<T> Wrap(T value) { }

	public static StructWrapper<T> Wrap(T value, bool persistant) { }

	public static StructWrapper<bool> Wrap(bool value) { }

}

