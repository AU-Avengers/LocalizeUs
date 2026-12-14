using TMPro;
using UnityEngine;

namespace LocalizeUs.RightToLeft;

public class TextPlacerComponent(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    public TextMeshPro TmpText;

    public bool RecentlyRightToLeft;
    public bool IsDefaultedToRight;
    public static TextAlignmentOptions GetOppositeAlignment(TextAlignmentOptions alignment)
    {
        return alignment switch
        {
            TextAlignmentOptions.Left => TextAlignmentOptions.Left,
            TextAlignmentOptions.BaselineLeft => TextAlignmentOptions.BaselineRight,
            TextAlignmentOptions.BaselineRight => TextAlignmentOptions.BaselineLeft,
            TextAlignmentOptions.BottomLeft => TextAlignmentOptions.BottomRight,
            TextAlignmentOptions.BottomRight => TextAlignmentOptions.BottomLeft,
            TextAlignmentOptions.CaplineLeft => TextAlignmentOptions.CaplineRight,
            TextAlignmentOptions.CaplineRight => TextAlignmentOptions.CaplineLeft,
            TextAlignmentOptions.MidlineLeft => TextAlignmentOptions.MidlineRight,
            TextAlignmentOptions.MidlineRight => TextAlignmentOptions.MidlineLeft,
            TextAlignmentOptions.TopLeft => TextAlignmentOptions.TopRight,
            TextAlignmentOptions.TopRight => TextAlignmentOptions.TopLeft,
            _ => alignment,
        };
    }
    public void Awake()
    {
        TmpText = GetComponent<TextMeshPro>();
        IsDefaultedToRight = TmpText.alignment.ToDisplayString().Contains("Right");
    }

    public void FixedUpdate()
    {
        if (!TmpText)
        {
            Destroy(this);
        }

        if (!IsDefaultedToRight && RecentlyRightToLeft != CustomLocalizationProvider.UseRightToLeft)
        {
            RecentlyRightToLeft = CustomLocalizationProvider.UseRightToLeft;
            TmpText.alignment = GetOppositeAlignment(TmpText.alignment);
        }
        // TmpText.isRightToLeftText = CustomLocalizationProvider.UseRightToLeft;
    }
}