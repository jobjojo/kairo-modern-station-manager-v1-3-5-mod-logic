using System.Runtime.InteropServices;

namespace kairo.unity.mono;

[StructLayout((LayoutKind)0, Size = 12)]
public struct KairoFrameworkFieldAccessor
{
	public delegate object GetDelegate();

	public delegate void SetDelegate(object value);

	public string Name;

	public GetDelegate GetMethod;

	public SetDelegate SetMethod;
}
