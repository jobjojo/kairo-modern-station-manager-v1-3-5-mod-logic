using kairo.unity.ui;

namespace kairo.unity.form;

public class DialogForm : LibraryFormBase
{
	public static int dialogResult_;

	private const int FRAME_MAX = 24;

	private int frame_;

	private bool end_;

	private string title_;

	private string message_;

	private TextLayout textLay_;

	private int buttonWidth_;

	private int[] buttonResults_;

	private string[] buttonTexts_;

	private const int TITLE_H = 21;

	private const int MESSAGE_H = 89;

	private const int FOOTER_H = 21;

	private const int WINDOW_W = 200;

	private const int WINDOW_H = 131;

	public static void Start(int type, string title, string message, string cmds)
	{
	}

	public static bool IsEnd()
	{
		return false;
	}

	public static int GetResult()
	{
		return 0;
	}

	public DialogForm(int type, string title, string message, string cmds)
		: base(0)
	{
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

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}
}
