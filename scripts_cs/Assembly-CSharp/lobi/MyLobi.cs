using kairo.unity.system.lobi;
using main;

namespace lobi;

public class MyLobi : LobiManager
{
	private AppData apdat_;

	private static bool GLOBAL;

	public static int CHAT_NUMBER_GENERAL;

	public static int RANKING_NUMBER_PLAY_POINT;

	private static readonly string[] CHAT_URL;

	private MyLobi()
	{
	}

	protected override long[][] GetScoreList()
	{
		return null;
	}

	public new static MyLobi GetInstance()
	{
		return null;
	}

	public new void Open(int type, int number)
	{
	}

	protected override bool IsGlobal()
	{
		return false;
	}
}
