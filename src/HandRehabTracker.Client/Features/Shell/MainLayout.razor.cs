using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace HandRehabTracker.Client.Features.Shell;

public partial class MainLayout : LayoutComponentBase
{
    private bool _drawerOpen = true;
    private bool _isDarkMode = true;
    private MudTheme _theme = new();

    public MudTheme Theme => _theme;

    public bool IsDarkMode => _isDarkMode;

    public string ThemeToggleIcon => _isDarkMode
        ? Icons.Material.Filled.LightMode
        : Icons.Material.Filled.DarkMode;

    protected override void OnInitialized()
    {
        base.OnInitialized();

        _theme = new MudTheme
        {
            PaletteDark = BuildDarkPalette(),
            PaletteLight = BuildLightPalette(),
            LayoutProperties = new LayoutProperties
            {
                DefaultBorderRadius = "14px"
            }
        };
    }

    private void ToggleDrawer()
    {
        _drawerOpen = !_drawerOpen;
    }

    private void ToggleTheme()
    {
        _isDarkMode = !_isDarkMode;
    }

    private static PaletteDark BuildDarkPalette()
    {
        return new PaletteDark
        {
            Primary = "#4EF2D8",
            Secondary = "#9BFF6A",
            Surface = "#11171C",
            Background = "#0B1114",
            BackgroundGray = "#0C151A",
            AppbarBackground = "rgba(10,16,20,0.86)",
            AppbarText = "#EAF3F5",
            DrawerBackground = "#0C1419",
            DrawerText = "#CFE6EC",
            DrawerIcon = "#8EA5AE",
            TextPrimary = "#EAF3F5",
            TextSecondary = "#9FB1BA",
            ActionDefault = "#B5C5CC",
            ActionDisabled = "#62737A",
            ActionDisabledBackground = "#1C272D",
            Divider = "#1E2B31",
            LinesDefault = "#1E2B31",
            TableLines = "#1E2B31",
            Info = "#61A8FF",
            Success = "#65F2B1",
            Warning = "#FFE06B",
            Error = "#FF5D6F",
            OverlayLight = "#0C151AB3"
        };
    }

    private static PaletteLight BuildLightPalette()
    {
        return new PaletteLight
        {
            Primary = "#1E96A8",
            Secondary = "#5ACB78",
            Background = "#F5F9FA",
            Surface = "#FFFFFF",
            AppbarBackground = "rgba(245,249,250,0.92)",
            AppbarText = "#0E1A20",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#1B2B33",
            DrawerIcon = "#3A515E",
            TextPrimary = "#0E1A20",
            TextSecondary = "#5C707B",
            Divider = "#D8E2E6",
            LinesDefault = "#D8E2E6",
            TableLines = "#D8E2E6"
        };
    }

}
