using System.Collections.Generic;
using kairo.unity.form;
using kairo.unity.ui;

namespace form;

public class FormManager : FormManagerBase
{
	private static FormManager instance_;

	private long startTime_;

	private int lastTopFormId_;

	private Stack<FormBase> tmpStack_;

	internal FormManager()
	{
	}

	public new static FormManager GetInstance()
	{
		return null;
	}

	public override void Resume()
	{
	}

	protected override void PreUpdate()
	{
	}

	protected override void Updated()
	{
	}

	protected override void PreDraw()
	{
	}

	protected override void Drawn()
	{
	}

	public bool RemoveForm(FormBase form)
	{
		return false;
	}

	public void DrawBackForm(Graphics g)
	{
	}

	public SubForm GetSubForm(int type)
	{
		return null;
	}

	public bool IsDrawAll()
	{
		return false;
	}

	public void PushTmpStack(FormBase form)
	{
	}

	public FormBase PopTmpStack()
	{
		return null;
	}
}
