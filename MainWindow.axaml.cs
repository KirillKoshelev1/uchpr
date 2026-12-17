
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
        // Получение исходных данных
        string model = ModelInput.Text?.Trim() ?? "";

        // Проверка модели компьютера
        if (string.IsNullOrWhiteSpace(model))
        {
            ResultText.Text = "Ошибка: введите модель компьютера.";
            return;
        }

        // Проверка частоты процессора
        string frequencyText = FrequencyInput.Text?.Trim() ?? "";

        bool frequencyValid =
            double.TryParse(frequencyText, NumberStyles.Float, CultureInfo.CurrentCulture, out double frequency) ||
            double.TryParse(frequencyText, NumberStyles.Float, CultureInfo.InvariantCulture, out frequency);

        if (!frequencyValid || double.IsNaN(frequency) || double.IsInfinity(frequency) || frequency <= 0)
        {
            ResultText.Text = "Ошибка: введите корректную частоту процессора.";
            return;
        }

        // Проверка количества ядер
        if (!int.TryParse(CoresInput.Text, out int cores) || cores <= 0)
        {
            ResultText.Text = "Ошибка: количество ядер должно быть целым числом больше нуля.";
            return;
        }

        // Проверка оперативной памяти
        if (!int.TryParse(RamInput.Text, out int ram) || ram <= 0)
        {
            ResultText.Text = "Ошибка: объём ОЗУ должен быть целым числом больше нуля.";
            return;
        }

        // Проверка выбора операции
        if (IndexRadio.IsChecked != true && OfficeRadio.IsChecked != true && WorkRadio.IsChecked != true)
        {
            ResultText.Text = "Ошибка: выберите операцию.";
            return;
        }

        // Первая операция: индекс производительности
        if (IndexRadio.IsChecked == true)
        {
            double index = frequency * ram;

            if (MultiCoreCheckBox.IsChecked == true)
            {
                index *= cores;
            }

            ResultText.Text = $"Модель компьютера: {model}\n" +
                              $"Частота процессора: {frequency:F2} ГГц\n" +
                              $"Количество ядер: {cores}\n" +
                              $"Объём ОЗУ: {ram} ГБ\n\n" +
                              $"Индекс производительности: {index:F2}";
        }

        // Вторая операция: офисные задачи
        else if (OfficeRadio.IsChecked == true)
        {
            bool suitable = frequency >= 2 && cores >= 2 && ram >= 4;

            ResultText.Text = $"Модель компьютера: {model}\n\n" +
                              "Проверка офисных задач:\n" +
                              $"Частота процессора: {frequency} ГГц\n" +
                              $"Количество ядер: {cores}\n" +
                              $"Объём ОЗУ: {ram} ГБ\n\n" +
                              (suitable
                                  ? "Компьютер подходит для офисных задач."
                                  : "Компьютер не подходит для офисных задач.");
        }

        // Третья операция: учебные и рабочие задачи
        else if (WorkRadio.IsChecked == true)
        {
            bool suitable = frequency >= 3 && cores >= 4 && ram >= 8;

            ResultText.Text = $"Модель компьютера: {model}\n\n" +
                              "Проверка учебных и рабочих задач:\n" +
                              $"Частота процессора: {frequency} ГГц\n" +
                              $"Количество ядер: {cores}\n" +
                              $"Объём ОЗУ: {ram} ГБ\n\n" +
                              (suitable
                                  ? "Компьютер подходит для учебных и рабочих задач."
                                  : "Компьютер не подходит для учебных и рабочих задач.");
        }
    }
}
