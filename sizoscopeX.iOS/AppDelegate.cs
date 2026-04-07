using Avalonia;
using Avalonia.iOS;
using Avalonia.Media;
using Foundation;
using sizoscopeX.Core;
using UIKit;

namespace sizoscopeX.iOS;

[Register("AppDelegate")]
public class AppDelegate : AvaloniaAppDelegate<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .With(new FontManagerOptions
            {
                DefaultFamilyName = "avares://Avalonia.Fonts.Inter/Assets#Inter"
            });
    }
}
