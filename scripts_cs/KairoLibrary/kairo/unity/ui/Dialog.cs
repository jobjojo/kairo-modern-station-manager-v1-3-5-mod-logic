namespace kairo.unity.ui;

public class Dialog
{
	public const int BUTTON_CANCEL = 2;

	public const int BUTTON_NO = 8;

	public const int BUTTON_OK = 1;

	public const int BUTTON_YES = 4;

	public const int DIALOG_ERROR = 2;

	public const int DIALOG_INFO = 0;

	public const int DIALOG_WARNING = 1;

	public const int DIALOG_YESNO = 3;

	public const int DIALOG_YESNOCANCEL = 4;

	private Font font_;

	private string title_;

	private string msg_;

	private string[] cmds_;

	private int background_;

	private int type_;

	private string url_;

	public Dialog(int type, string title)
	{
	}

	public void SetFont(Font f)
	{
	}

	public void SetText(string msg)
	{
	}

	public void SetButtons(params string[] buttons)
	{
	}

	public void SetBackground(int c)
	{
	}

	public void SetSoftLabel(int key, string label)
	{
	}

	public int Show()
	{
		return 0;
	}
}
