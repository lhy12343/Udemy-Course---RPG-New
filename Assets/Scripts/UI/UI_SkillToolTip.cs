using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillDescription;
    [SerializeField] private TextMeshProUGUI skillRequirements;

    public void ShowToolTip(bool show, RectTransform targetRect, Skill_DataSo skillData)
    {
        base.ShowToolTip(show, targetRect);

        if (show == false)
            return;

        if (skillData == null)
            return;

        skillName.text = skillData.displayName;
        skillDescription.text = skillData.description;
        skillRequirements.text = "Requirements: \n "
            + " -" + skillData.cost + " skill points.";
    }
}
