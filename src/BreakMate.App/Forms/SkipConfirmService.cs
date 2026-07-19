using BreakMate.Core.Localization;

namespace BreakMate.App.Forms;

/// <summary>
/// Runs the skip-confirmation flow. With double-confirm enabled the user must confirm twice;
/// cancelling at any step aborts the skip. The caller pauses the countdown around this call so
/// timing is frozen while a dialog is open.
/// </summary>
internal static class SkipConfirmService
{
    /// <summary>Returns true only when the user confirms every required step.</summary>
    public static bool Confirm(IWin32Window owner, ILocalizationService loc, bool doubleConfirm)
    {
        if (!Ask(owner, loc, StringKeys.ConfirmSkipFirst))
        {
            return false;
        }

        if (doubleConfirm && !Ask(owner, loc, StringKeys.ConfirmSkipSecond))
        {
            return false;
        }

        return true;
    }

    private static bool Ask(IWin32Window owner, ILocalizationService loc, string messageKey)
    {
        var result = MessageBox.Show(
            owner,
            loc[messageKey],
            loc[StringKeys.ConfirmTitle],
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        return result == DialogResult.OK;
    }
}
