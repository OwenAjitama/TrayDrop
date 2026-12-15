using Microsoft.UI.Xaml.Markup;

namespace TrayDrop.Services
{
    [MarkupExtensionReturnType(ReturnType = typeof(string))]
    public sealed class TranslateExtension : MarkupExtension
    {
        public string Text { get; set; } = string.Empty;

        protected override object ProvideValue() => LocalizationService.T(Text);
    }
}
