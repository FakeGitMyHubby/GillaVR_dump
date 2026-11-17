namespace UnityEngine.Audio;

[UsedByNativeCode]
public interface IAudioGenerator : T
{

	public GeneratorInstance CreateInstance(ControlContext context, Nullable<AudioFormat> nestedFormat, CreationParameters creationParameters) { }

}

