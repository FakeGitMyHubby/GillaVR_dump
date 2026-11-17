namespace UnityEngine.Animations;

[MovedFrom("UnityEngine.Experimental.Animations")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationStream.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationStream.h")]
[RequiredByNativeCode]
public struct AnimationStream
{
	private uint m_AnimatorBindingsVersion; //Field offset: 0x0
	private nint constant; //Field offset: 0x8
	private nint input; //Field offset: 0x10
	private nint output; //Field offset: 0x18
	private nint workspace; //Field offset: 0x20
	private nint inputStreamAccessor; //Field offset: 0x28
	private nint animationHandleBinder; //Field offset: 0x30

}

