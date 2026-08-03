using Godot;
using System;

[GlobalClass]
public partial class UseableSkillResource : BaseSkillResource
{
	public enum SkillCostType
	{
		HP,
		MP
	}

	[Export] SkillCostType skillCostType = SkillCostType.MP;
	[Export] int skillCostAmount = 0;
	[Export] UseableActionResource useableActionResource;

	[ExportCategory("Defensive Actions")]
    [Export] bool canGuard = false;
    [Export] bool canReversal = false;
    [Export] bool canDodge = false;

	public UseableActionResource GetUseableActionResource() { return useableActionResource; }
	public SkillCostType GetSkillCostType() { return skillCostType; }
	public int GetSkillCostAmount() { return skillCostAmount; }

	public bool GetCanGuard() { return canGuard; }
	public bool GetCanReversal() { return canReversal; }
	public bool GetCanDodge() { return canDodge; }
}
