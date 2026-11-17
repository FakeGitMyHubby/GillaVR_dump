namespace UnityEngine.Rendering.RenderGraphModule;

internal class DebugMessageHandler : ScriptableObject
{
	public class DebugDataPayload : IPayload
	{
		public string graphName; //Field offset: 0x18
		public EntityId executionId; //Field offset: 0x20
		public DebugData debugData; //Field offset: 0x28

		public DebugDataPayload() { }

	}

	public abstract class IPayload
	{
		public int version; //Field offset: 0x10

		public bool isCompatible
		{
			 get { } //Length: 16
		}

		protected IPayload() { }

		public bool get_isCompatible() { }

	}

	public enum MessageType : byte
	{
		Activate = null,
		DebugData = null,
		AnalyticsData = null,
	}

	internal enum ResourceType : int
	{
		BlueNoiseTextures = null,
		SobolMatrices = null,
		All = null,
	}

	internal const int k_Version = null; //Field offset: 0x0
	private static readonly Guid s_EditorToPlayerGuid; //Field offset: 0x0
	private static readonly Guid s_PlayerToEditorGuid; //Field offset: 0x10
	private Action<MessageType, IPayload> m_UserCallback; //Field offset: 0x18

	private static DebugMessageHandler() { }

	public DebugMessageHandler() { }

	internal static ValueTuple<MessageType, IPayload> DeserializeMessage(byte[] data) { }

	private void InternalCallback(MessageEventArgs msg) { }

	public void Register(Action<MessageType, IPayload> callback) { }

	public void Send(MessageType messageType, IPayload payload = null) { }

	internal static byte[] SerializeMessage(MessageType type, IPayload payload = null) { }

	public void UnregisterAll() { }

}

