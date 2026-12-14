using kairo.unity.ui;

namespace form;

public sealed class DebugForm : MyFormBase
{
	private const int STATE_MAIN = 0;

	private const int STATE_CHARA = 1;

	private const int STATE_ATLAS = 2;

	private const int STATE_FUKIDASHI = 3;

	private const int STATE_FUKIDASHI2 = 4;

	private const int PLATFORM_ANDROID = 0;

	private const int PLATFORM_IOS = 1;

	private const int PLATFORM_END = 2;

	private static readonly int[] PLATFORMS;

	private static readonly string[] PLATFORM_NAMES;

	private static readonly int FUKIDASHI_PAGE_MAX;

	private int state_;

	private int select_;

	private int scrollValue_;

	private int frame_;

	private int frame2_;

	private int mapIndex_;

	private bool soundAuto_;

	private int dialogIndex_;

	private int eventMsgIndex_;

	private int talkIndex_;

	private int newsIndex_;

	private int mapSelectMenuIndex_;

	private int mailIndex_;

	private int charaIndex_;

	private int chipModelIndex_;

	private int carModelIndex_;

	private int routeIndex_;

	private int researchProgressTime_;

	private int bgmIndex_;

	private int seIndex_;

	private int sebFrame_;

	private int characterIndex_;

	private int rankingIndex_;

	private int eventIndex_;

	private int atlasIndex_;

	private int platform_;

	private int fukidashiPage_;

	private int mailPopupIndex_;

	private int tutorialIndex_;

	public static readonly string[] DEBUG_FUKIDASHI_TEXT;

	public static readonly int[] DEBUG_FUKIDASHI_COLOR;

	private static readonly int FUKIDASHI2_PAGE_MAX;

	public DebugForm()
		: base(0)
	{
	}

	private string[][][] GetText()
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawSelectButton(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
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
