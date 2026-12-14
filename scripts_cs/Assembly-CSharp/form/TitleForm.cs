using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class TitleForm : MyFormBase
{
	private const int STATE_FADE_IN = 0;

	private const int STATE_MENU = 1;

	private static readonly int[][] SOFT_LABELS;

	private const int MENU_START = 0;

	private static readonly string[] TITLE_NAMES;

	private const int RESTITLE_SEB_BACK = 0;

	private const int RESTITLE_SEB_BUTTON = 1;

	private const int RESTITLE_SEB_LOG = 2;

	private const int RESTITLE_SEB_LIGHT_EFFECT = 3;

	private const int RESTITLE_SEB_FRONT = 4;

	private const int RESTITLE_SEB_TRAIN = 5;

	private const int RESTITLE_SEB_BG = 6;

	private const int DLGID_START_NEW_GAME = 99;

	private const int DLGID_EXIT = 98;

	private const int DLGID_SITE = 97;

	private int state_;

	private int selMenu_;

	private int trainX_;

	public ResourceManager resTitle_;

	private int wait_;

	private int bgmModeStep_;

	private int frame_;

	private int loopCounter_;

	private string ver_;

	private long logoTouchBegin_;

	public TitleForm()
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

	private void LoadResource()
	{
	}

	public override bool Update()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	public void SetSoftLabel()
	{
	}

	private void NewGame()
	{
	}

	private bool ContinueGame()
	{
		return false;
	}

	public void PlayBgm()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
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

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
