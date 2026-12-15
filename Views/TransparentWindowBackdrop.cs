using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace TrayDrop.Views
{
    internal sealed class TransparentWindowBackdrop : SystemBackdrop
    {
        private Windows.UI.Composition.Compositor? _compositor;

        protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
        {
            DispatcherQueue.EnsureSystemDispatcherQueue();
            _compositor ??= new Windows.UI.Composition.Compositor();
            target.SystemBackdrop = _compositor.CreateColorBrush(Colors.Transparent);
        }

        protected override void OnTargetDisconnected(ICompositionSupportsSystemBackdrop target)
        {
            var brush = target.SystemBackdrop;
            target.SystemBackdrop = null;
            brush?.Dispose();
            _compositor?.Dispose();
            _compositor = null;
        }
    }
}
