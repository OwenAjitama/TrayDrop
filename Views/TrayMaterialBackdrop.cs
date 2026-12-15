using Microsoft.UI.Composition;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;

namespace TrayDrop.Views
{
    internal sealed class TrayMaterialBackdrop : SystemBackdrop
    {
        private readonly string _material;
        private readonly SystemBackdropConfiguration _configuration = new() { IsInputActive = true };
        private ISystemBackdropControllerWithTargets? _controller;

        private TrayMaterialBackdrop(string material)
        {
            _material = material;
        }

        public static TrayMaterialBackdrop? Create(string material) => material switch
        {
            "Mica" or "MicaAlt" when MicaController.IsSupported() => new TrayMaterialBackdrop(material),
            "Acrylic" or "ThinAcrylic" when DesktopAcrylicController.IsSupported() => new TrayMaterialBackdrop(material),
            _ => null
        };

        protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
        {
            base.OnTargetConnected(target, xamlRoot);
            DispatcherQueue.EnsureSystemDispatcherQueue();
            SyncSystemConfiguration(target, xamlRoot);
            _controller = _material switch
            {
                "Mica" => new MicaController { Kind = MicaKind.Base },
                "MicaAlt" => new MicaController { Kind = MicaKind.BaseAlt },
                "Acrylic" => new DesktopAcrylicController { Kind = DesktopAcrylicKind.Base },
                _ => new DesktopAcrylicController { Kind = DesktopAcrylicKind.Thin }
            };
            _controller.SetSystemBackdropConfiguration(_configuration);
            _controller.AddSystemBackdropTarget(target);
        }

        protected override void OnDefaultSystemBackdropConfigurationChanged(
            ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
        {
            base.OnDefaultSystemBackdropConfigurationChanged(target, xamlRoot);
            SyncSystemConfiguration(target, xamlRoot);
        }

        private void SyncSystemConfiguration(ICompositionSupportsSystemBackdrop target, XamlRoot root)
        {
            var defaults = GetDefaultSystemBackdropConfiguration(target, root);
            // The tray keeps its material when Windows moves input focus to another window.
            _configuration.Theme = defaults.Theme;
            _configuration.HighContrastBackgroundColor = defaults.HighContrastBackgroundColor;
            _configuration.IsHighContrast = defaults.IsHighContrast;
        }

        protected override void OnTargetDisconnected(ICompositionSupportsSystemBackdrop target)
        {
            if (_controller is not null)
            {
                _controller.RemoveSystemBackdropTarget(target);
                ((IDisposable)_controller).Dispose();
                _controller = null;
            }
            base.OnTargetDisconnected(target);
        }
    }
}
