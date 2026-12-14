using System.Collections;
using System.Diagnostics;
using form;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace system.form;

public class LoginForm : MyFormBase
{
	public const int FORMID_LOGIN = 911;

	public const int TYPE_MYPAGE = 0;

	public const int TYPE_LOGIN = 1;

	private const int FILL_MARGIN_W = 4;

	private const int FILL_MARGIN_H = 1;

	public const string ENC_KEY_0 = "0";

	public const string ENC_KEY_1 = "1";

	public const string ENC_KEY_2 = "2";

	public const string ENC_KEY_3 = "3";

	public const string ENC_KEY_4 = "4";

	public const string ENC_PID_ERR_01 = "E101";

	public const string ENC_PID_ERR_02 = "E102";

	public const string ENC_USRID_ERR_01 = "E111";

	public const string ENC_FRIID_ERR_01 = "E121";

	public const string ENC_FRIID_ERR_02 = "E122";

	internal new IApplication app_;

	internal Main main_;

	internal new FormManager formMan_;

	private string[] selectButtons_;

	private int select_;

	private static long touchBegin_;

	private static string msg_;

	private static bool flgLogin;

	public LoginForm()
		: base(0)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public static void DrawButton(Graphics g, int x, int y)
	{
	}

	public new static bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	[DebuggerHidden]
	public IEnumerator CheckOpenPage()
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator OpenLoginPage()
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator OpenMyPage()
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator GetUsrObjIdFromSrv(string key)
	{
		return null;
	}

	public static string GetUsrObjId()
	{
		return null;
	}

	public static bool IsLogined()
	{
		return false;
	}

	public static bool isOpenLoginPage()
	{
		return false;
	}

	public static string GetKey()
	{
		return null;
	}

	public static void SetKey()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}
}
