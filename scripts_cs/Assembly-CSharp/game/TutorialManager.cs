using data;
using kairo.unity.ui;
using main;

namespace game;

public class TutorialManager
{
	private static TutorialManager instance_;

	private static AppData apdat_;

	private TutorialData tutorial_;

	private TextLayout textLay_;

	static TutorialManager()
	{
	}

	private TutorialManager()
	{
	}

	public static TutorialManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void Update()
	{
	}

	private void SetTutorial(TutorialData tutorial)
	{
	}

	private TutorialData SearchNewTutorial(TutorialData excludeTutorial = null)
	{
		return null;
	}

	private TutorialData SearchSuspendedTutorial()
	{
		return null;
	}

	private void ResumeTutorial()
	{
	}

	private bool CheckTerm(int[][] script)
	{
		return false;
	}

	private void EndTutorial()
	{
	}

	public bool IsTutoring()
	{
		return false;
	}

	public int GetTargetType()
	{
		return 0;
	}

	public int GetTargetMenu()
	{
		return 0;
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	public static void Draw(Graphics g, TutorialData tutorial, int x, int y)
	{
	}
}
