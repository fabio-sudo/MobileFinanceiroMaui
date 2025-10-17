namespace MauiFinanceApp.Converters
{
    public class CorTransacaoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            // Supondo que "Tipo" seja bool: true = Entrada, false = Saída
            if (value is bool isEntrada)
            {
                return isEntrada ? Color.FromArgb("#21a365") : Colors.LightCoral;
            }

            // Caso seja string "Entrada"/"Saida":
            if (value is string tipo)
            {
                return tipo.ToLower() == "entrada" ? Color.FromArgb("#21a365") : Colors.LightCoral;
            }

            return Colors.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
