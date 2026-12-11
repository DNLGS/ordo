using MudBlazor;

namespace Ordo.Web.Services;

/// <summary>Design tokens from docs/DESIGN.md B2.</summary>
public static class OrdoTheme
{
    public static MudTheme Instance { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#2563EB",
            Background = "#FFFFFF",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#0F172A",
            DrawerBackground = "#F8FAFC",
            DrawerText = "#0F172A",
            TextPrimary = "#0F172A",
            TextSecondary = "#64748B",
            LinesDefault = "#E2E8F0",
            Divider = "#E2E8F0",
            Error = "#DC2626",
            Warning = "#D97706",
            Success = "#16A34A",
        },
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "6px", DrawerWidthLeft = "240px" },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = ["Segoe UI", "system-ui", "sans-serif"] },
        },
    };
}
