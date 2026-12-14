using System.Collections;
using System.Diagnostics;
using form;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace system.form;

public class RankingForm : MyFormBase
{
	public const int FORMID_RANKING = 912;

	public const int PROC_TYPE_OPEN = 10;

	public const int PROC_TYPE_OPEN_ALL = 11;

	public const int PROC_TYPE_SET = 20;

	public const int PROC_TYPE_SET_VIEW = 21;

	public const int PROC_TYPE_SET_OPEN = 22;

	public const int PROC_TYPE_SET_OPEN_ALL = 23;

	public const string ENC_PID_ERR_01 = "E201";

	public const string ENC_PID_ERR_02 = "E202";

	public const string ENC_USRID_ERR_01 = "E211";

	public const string ENC_USRID_ERR_02 = "E212";

	public const string ENC_USRID_ERR_03 = "E213";

	public const string ENC_RET_ERR_01 = "E221";

	public const string ENC_RET_ERR_02 = "E222";

	private new static IApplication app_;

	private static Main main_;

	private new static FormManager formMan_;

	private static string value_;

	private static string type_;

	private static int proc_;

	private static string msg_;

	private static string ret_;

	public RankingForm()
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

	public static void DrawButton(Graphics g, int x, int y, int type = 0, string value = "0", int proc = 10)
	{
	}

	public new static bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public static void DoProcRanking(int proc, string type = "0", string value = "0")
	{
	}

	[DebuggerHidden]
	public IEnumerator SetRankData(string value, string type, string pid)
	{
		return null;
	}

	[DebuggerHidden]
	private IEnumerator SetAndViewRankData(string value, string type, string pid)
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator SetAndOpenRankData(string value, string type, string pid)
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator SetAndOpenAllRankData()
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator OpenRankPage(string type, string pid)
	{
		return null;
	}

	[DebuggerHidden]
	public IEnumerator OpenAllRankPage()
	{
		return null;
	}
}
