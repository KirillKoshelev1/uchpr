
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace uchpr;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        CalculateButton.Click += CalculateButton_Click;
    }

    private void CalculateButton_Click(object? sender, RoutedEventArgs e)
    {
        // Получение модели компьютера
        string model = ModelInput.Text?.Trim() ?? "";

        // Проверка модели
        if (string.IsNullOrWhiteSpace(model))
        {
            ResultText.Text = "Ошибка: введите модель компьютера.";
            return;
        }

        // Получение и проверка частоты процессора
        string frequencyText = FrequencyInput.Text?.Trim() ?? "";

        bool frequencyValid =
            double.TryParse(frequencyText, NumberStyles.Float, CultureInfo.CurrentCulture, out double frequency) ||
            double.TryParse(frequencyText, NumberStyles.Float, CultureInfo.InvariantCulture, out frequency);

        if (!frequencyValid || double.IsNaN(frequency) || double.IsInfinity(frequency) || frequency <= 0)
        {
            ResultText.Text = "Ошибка: частота процессора должна быть числом больше нуля.";
            return;
        }

        // Получение и проверка количества ядер
        if (!int.TryParse(CoresInput.Text, out int cores) || cores <= 0)
        {
            ResultText.Text = "Ошибка: количество ядер должно быть целым числом больше нуля.";
            return;
        }

        // Получение и проверка объёма ОЗУ
        if (!int.TryParse(RamInput.Text, out int ram) || ram <= 0)
        {
            ResultText.Text = "Ошибка: объём ОЗУ должен быть целым числом больше нуля.";
            return;
        }

        // Проверка выбранной операции
        if (IndexRadio.IsChecked != true)
        {
            ResultText.Text = "Ошибка: выберите операцию.";
            return;
        }

        // Расчёт индекса производительности
        double index = frequency * ram;

        // Учёт количества ядер
        if (MultiCoreCheckBox.IsChecked == true)
        {
            index *= cores;
        }

        // Вывод результата
        ResultText.Text = $"Модель компьютера: {model}\n" +
                          $"Частота процессора: {frequency:F2} ГГц\n" +
                          $"Количество ядер: {cores}\n" +
                          $"Объём ОЗУ: {ram} ГБ\n\n" +
                          $"Индекс производительности: {index:F2}";
    }
}
