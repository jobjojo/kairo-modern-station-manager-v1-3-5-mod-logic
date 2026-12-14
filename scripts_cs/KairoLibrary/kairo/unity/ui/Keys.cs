using System;

namespace kairo.unity.ui;

[Flags]
public enum Keys
{
	None = -1,
	Left = 0x10000,
	Right = 0x40000,
	Up = 0x20000,
	Down = 0x80000,
	Select = 0x100000,
	Num0 = 1,
	Num1 = 2,
	Num2 = 4,
	Num3 = 8,
	Num4 = 0x10,
	Num5 = 0x20,
	Num6 = 0x40,
	Num7 = 0x80,
	Num8 = 0x100,
	Num9 = 0x200,
	Pound = 0x800,
	Asterisk = 0x400,
	Soft1 = 0x200000,
	Soft2 = 0x400000,
	Soft3 = 0x800000,
	Soft4 = 0x1000000,
	User1 = 0x2000000,
	User2 = 0x4000000,
	User3 = 0x8000000,
	User4 = 0x10000000,
	User5 = 0x20000000,
	User6 = 0x40000000,
	BBack = int.MinValue,
	Back = 0x8001
}
