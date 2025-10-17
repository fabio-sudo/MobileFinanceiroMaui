using System.Globalization;
using Microsoft.Maui.Controls;

namespace MauiFinanceApp.Behaviors
{
    public class CurrencyBehavior : Behavior<Entry>
    {
        bool _isChangingText;

        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += OnTextChanged;
            base.OnAttachedTo(entry);
        }


        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnTextChanged;
            base.OnDetachingFrom(entry);
        }

        [Obsolete]
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isChangingText)
                return;

            _isChangingText = true;
            var entry = (Entry)sender;

            Device.BeginInvokeOnMainThread(() =>
            {
                string apenasNumeros = new string(entry.Text?.Where(char.IsDigit).ToArray() ?? Array.Empty<char>());

                if (string.IsNullOrEmpty(apenasNumeros))
                {
                    entry.Text = string.Empty;
                    entry.CursorPosition = 0;
                    _isChangingText = false;
                    return;
                }

                if (decimal.TryParse(apenasNumeros, out decimal valor))
                {
                    valor /= 100;
                    string formatado = valor.ToString("N2", new CultureInfo("pt-BR"));
                    entry.Text = formatado;
                    entry.CursorPosition = formatado.Length;
                }

                _isChangingText = false;
            });
        }
    }
}
