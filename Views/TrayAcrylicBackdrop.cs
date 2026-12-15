using Microsoft.UI.Composition;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace TrayDrop.Views
{
    internal sealed class TrayAcrylicBackdrop : SystemBackdrop
    {
        private readonly DesktopAcrylicKind _kind;
        private DesktopAcrylicController? _controller;

        public TrayAcrylicBackdrop(DesktopAcrylicKind kind)
        {
            _kind = kind;
        }

        protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
        {
            base.OnTargetConnected(target, xamlRoot);
            DispatcherQueue.EnsureSystemDispatcherQueue();
            _controller = new DesktopAcrylicController { Kind = _kind };
            _controller.SetSystemBackdropConfiguration(GetDefaultSystemBackdropConfiguration(target, xamlRoot));
            _controller.AddSystemBackdropTarget(target);
        }

        protected override void OnTargetDisconnected(ICompositionSupportsSystemBackdrop target)
        {
            _controller?.Dispose();
            _controller = null;
            base.OnTargetDisconnected(target);
        }
    }
}
