using MudBlazor;

namespace Presentation.Services;

public class SMTheme : MudTheme
{
    public SMTheme()
    {
        PaletteLight = new PaletteLight()
        {
            Primary = "#036572",
            Secondary = "#FC9A8D",
            Background = MudBlazor.Colors.Shades.White,
            AppbarBackground = "#036572",
            DrawerBackground = MudBlazor.Colors.Shades.White,
            Surface = MudBlazor.Colors.Gray.Lighten5,
            TextPrimary = MudBlazor.Colors.Shades.Black,
            TextSecondary = MudBlazor.Colors.Gray.Darken1
        };
        PaletteDark = new PaletteDark()
        {
            Primary = "#05a8be",
            Secondary = "#FA573F",
            Background = MudBlazor.Colors.Gray.Darken1,
            AppbarBackground = "#036572",
            DrawerBackground = MudBlazor.Colors.Gray.Darken3,
            Surface = MudBlazor.Colors.Gray.Darken3,
            TextPrimary = MudBlazor.Colors.Shades.White,
            TextSecondary = MudBlazor.Colors.Gray.Lighten1
        };
    }
}
