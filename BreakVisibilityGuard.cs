using System;

namespace MomentForYou;

// Foreground ownership and visibility are different: Windows may show a
// reminder without granting it focus, especially for automatic reminders.
internal sealed class BreakVisibilityGuard
{
    private bool hadForeground;
    private TimeSpan? foregroundLostAt;

    internal void Reset()
    {
        hadForeground = false;
        foregroundLostAt = null;
    }

    internal bool ShouldDismiss(bool hasVisibleWindow, bool hasForeground, TimeSpan now)
    {
        if (!hasVisibleWindow) return true;
        if (hasForeground)
        {
            hadForeground = true;
            foregroundLostAt = null;
            return false;
        }
        // Failure to acquire focus is not a switch away from the break.
        if (!hadForeground) return false;
        // Ignore brief activation gaps while Windows settles focus or switches
        // between our monitor windows. A sustained switch still releases them.
        foregroundLostAt ??= now;
        return now - foregroundLostAt.Value >= TimeSpan.FromSeconds(1);
    }
}
