namespace UnityEngine.Audio;

public interface IAudioGenerator : PlayFabRequestEvent<ListGroupApplicationsRequest>
{

	public GeneratorInstance CreateInstance(ControlContext context, Nullable<AudioFormat> nestedFormat, CreationParameters creationParameters) { }

}

