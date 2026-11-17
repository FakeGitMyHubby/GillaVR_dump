namespace UnityEngine;

[NativeHeader("Runtime/Export/PlayerConnection/PlayerConnectionInternal.bindings.h")]
internal class PlayerConnectionInternal : Action<nint, nint, nint, nint, nint, nint, int, Action<TransformDispatchData>>
{

	public PlayerConnectionInternal() { }

	[FreeFunction("PlayerConnection_Bindings::DisconnectAll")]
	private static void DisconnectAll() { }

	[FreeFunction("PlayerConnection_Bindings::Initialize")]
	private static void Initialize() { }

	[FreeFunction("PlayerConnection_Bindings::IsConnected")]
	private static bool IsConnected() { }

	[FreeFunction("PlayerConnection_Bindings::PollInternal")]
	private static void PollInternal() { }

	[FreeFunction("PlayerConnection_Bindings::RegisterInternal")]
	private static void RegisterInternal(string messageId) { }

	private static void RegisterInternal_Injected(ref ManagedSpanWrapper messageId) { }

	[FreeFunction("PlayerConnection_Bindings::SendMessage")]
	private static void SendMessage(string messageId, byte[] data, int playerId) { }

	private static void SendMessage_Injected(ref ManagedSpanWrapper messageId, ref ManagedSpanWrapper data, int playerId) { }

	[FreeFunction("PlayerConnection_Bindings::TrySendMessage")]
	private static bool TrySendMessage(string messageId, byte[] data, int playerId) { }

	private static bool TrySendMessage_Injected(ref ManagedSpanWrapper messageId, ref ManagedSpanWrapper data, int playerId) { }

	private void UnityEngine.IPlayerEditorConnectionNative.DisconnectAll() { }

	private void UnityEngine.IPlayerEditorConnectionNative.Initialize() { }

	private bool UnityEngine.IPlayerEditorConnectionNative.IsConnected() { }

	private void UnityEngine.IPlayerEditorConnectionNative.Poll() { }

	private void UnityEngine.IPlayerEditorConnectionNative.RegisterInternal(Guid messageId) { }

	private void UnityEngine.IPlayerEditorConnectionNative.SendMessage(Guid messageId, byte[] data, int playerId) { }

	private bool UnityEngine.IPlayerEditorConnectionNative.TrySendMessage(Guid messageId, byte[] data, int playerId) { }

	private void UnityEngine.IPlayerEditorConnectionNative.UnregisterInternal(Guid messageId) { }

	[FreeFunction("PlayerConnection_Bindings::UnregisterInternal")]
	private static void UnregisterInternal(string messageId) { }

	private static void UnregisterInternal_Injected(ref ManagedSpanWrapper messageId) { }

}

