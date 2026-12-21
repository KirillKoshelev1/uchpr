
using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace uchpr;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _indexModel = "";
    private string _indexFrequency = "";
    private string _indexCores = "";
    private string _indexRam = "";
    private bool _includeMultiCore;

    private string _officeModel = "";
    private string _officeFrequency = "";
    private string _officeCores = "";
    private string _officeRam = "";

    private string _workModel = "";
    private string _workFrequency = "";
    private string _workCores = "";
    private string _workRam = "";

    private string _indexResult = "Введите данные компьютера для расчёта.";
    private string _officeResult = "Введите данные компьютера для проверки.";
    private string _workResult = "Введите данные компьютера для проверки.";

    
    private int _lastMainTabIndex = 0;
    private bool _isOpeningSettings = false;


    public string IndexModel
    {
        get => _indexModel;
        set
        {
            if (SetProperty(ref _indexModel, value))
                UpdateIndexResult();
        }
    }

    public string IndexFrequency
    {
        get => _indexFrequency;
        set
        {
            if (SetProperty(ref _indexFrequency, value))
                UpdateIndexResult();
        }
    }

    public string IndexCores
    {
        get => _indexCores;
        set
        {
            if (SetProperty(ref _indexCores, value))
                UpdateIndexResult();
        }
    }

    public string IndexRam
    {
        get => _indexRam;
        set
        {
            if (SetProperty(ref _indexRam, value))
                UpdateIndexResult();
        }
    }

    public bool IncludeMultiCore
    {
        get => _includeMultiCore;
        set
        {
            if (SetProperty(ref _includeMultiCore, value))
                UpdateIndexResult();
        }
    }

    public string OfficeModel
    {
        get => _officeModel;
        set
        {
            if (SetProperty(ref _officeModel, value))
                UpdateOfficeResult();
        }
    }

    public string OfficeFrequency
    {
        get => _officeFrequency;
        set
        {
            if (SetProperty(ref _officeFrequency, value))
                UpdateOfficeResult();
        }
    }

    public string OfficeCores
    {
        get => _officeCores;
        set
        {
            if (SetProperty(ref _officeCores, value))
                UpdateOfficeResult();
        }
    }

    public string OfficeRam
    {
        get => _officeRam;
        set
        {
            if (SetProperty(ref _officeRam, value))
                UpdateOfficeResult();
        }
    }

    public string WorkModel
    {
        get => _workModel;
        set
        {
            if (SetProperty(ref _workModel, value))
                UpdateWorkResult();
        }
    }

    public string WorkFrequency
    {
        get => _workFrequency;
        set
        {
            if (SetProperty(ref _workFrequency, value))
                UpdateWorkResult();
        }
    }

    public string WorkCores
    {
        get => _workCores;
        set
        {
            if (SetProperty(ref _workCores, value))
                UpdateWorkResult();
        }
    }

    public string WorkRam
    {
        get => _workRam;
        set
        {
            if (SetProperty(ref _workRam, value))
                UpdateWorkResult();
        }
    }

    public string IndexResult
    {
        get => _indexResult;
        private set => SetProperty(ref _indexResult, value);
    }

    public string OfficeResult
    {
        get => _officeResult;
        private set => SetProperty(ref _officeResult, value);
    }

    public string WorkResult
    {
        get => _workResult;
        private set => SetProperty(ref _workResult, value);
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;

        MainTabs.SelectionChanged += MainTabs_SelectionChanged;
    }

    private bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
            return false;

        field = value;

        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));

        return true;
    }

    // АВТОМАТИЧЕСКИЙ РАСЧЁТ ИНДЕКСА
    private void UpdateIndexResult()
    {
        string model = string.IsNullOrWhiteSpace(IndexModel)
            ? "—"
            : IndexModel.Trim();

        string frequencyText = IndexFrequency.Trim();
        string coresText = IndexCores.Trim();
        string ramText = IndexRam.Trim();

        bool frequencyValid = TryParseFrequency(
            frequencyText, out double frequency);

        bool coresValid = int.TryParse(
            coresText, out int cores) && cores > 0;

        bool ramValid = int.TryParse(
            ramText, out int ram) && ram > 0;

        string result =
            $"Модель компьютера: {model}\n" +
            $"Частота процессора: {DisplayValue(frequencyText)} ГГц\n" +
            $"Количество ядер: {DisplayValue(coresText)}\n" +
            $"Объём ОЗУ: {DisplayValue(ramText)} ГБ\n\n";

        if (string.IsNullOrWhiteSpace(IndexModel) ||
            string.IsNullOrWhiteSpace(frequencyText) ||
            string.IsNullOrWhiteSpace(coresText) ||
            string.IsNullOrWhiteSpace(ramText))
        {
            IndexResult = result +
                "Заполните все поля для расчёта индекса.";
            return;
        }

        if (!frequencyValid || !coresValid || !ramValid)
        {
            IndexResult = result +
                "Ошибка: проверьте правильность введённых значений.";
            return;
        }

        double index = frequency * ram;

        if (IncludeMultiCore)
            index *= cores;

        IndexResult = result +
            $"Индекс производительности: {index:F2}";
    }

    // АВТОМАТИЧЕСКАЯ ПРОВЕРКА ОФИСНЫХ ЗАДАЧ
    private void UpdateOfficeResult()
    {
        OfficeResult = BuildSuitabilityResult(
            OfficeModel,
            OfficeFrequency,
            OfficeCores,
            OfficeRam,
            "Проверка офисных задач:",
            2,
            2,
            4);
    }

    // АВТОМАТИЧЕСКАЯ ПРОВЕРКА УЧЕБНЫХ И РАБОЧИХ ЗАДАЧ
    private void UpdateWorkResult()
    {
        WorkResult = BuildSuitabilityResult(
            WorkModel,
            WorkFrequency,
            WorkCores,
            WorkRam,
            "Проверка учебных и рабочих задач:",
            3,
            4,
            8);
    }

    // ФОРМИРОВАНИЕ РЕЗУЛЬТАТА ПРОВЕРКИ
    private string BuildSuitabilityResult(
        string model,
        string frequencyText,
        string coresText,
        string ramText,
        string operationTitle,
        double minFrequency,
        int minCores,
        int minRam)
    {
        model = model.Trim();
        frequencyText = frequencyText.Trim();
        coresText = coresText.Trim();
        ramText = ramText.Trim();

        bool frequencyValid = TryParseFrequency(
            frequencyText, out double frequency);

        bool coresValid = int.TryParse(
            coresText, out int cores) && cores > 0;

        bool ramValid = int.TryParse(
            ramText, out int ram) && ram > 0;

        string result =
            $"Модель компьютера: {DisplayValue(model)}\n" +
            $"Частота процессора: {DisplayValue(frequencyText)} ГГц\n" +
            $"Количество ядер: {DisplayValue(coresText)}\n" +
            $"Объём ОЗУ: {DisplayValue(ramText)} ГБ\n\n" +
            operationTitle + "\n";

        if (string.IsNullOrWhiteSpace(model) ||
            string.IsNullOrWhiteSpace(frequencyText) ||
            string.IsNullOrWhiteSpace(coresText) ||
            string.IsNullOrWhiteSpace(ramText))
        {
            return result +
                "Заполните все поля для получения результата.";
        }

        if (!frequencyValid || !coresValid || !ramValid)
        {
            return result +
                "Ошибка: проверьте правильность введённых значений.";
        }

        bool suitable =
            frequency >= minFrequency &&
            cores >= minCores &&
            ram >= minRam;

        return result + (suitable
            ? "Компьютер соответствует заданным требованиям."
            : "Компьютер не соответствует заданным требованиям.");
    }

    private bool TryParseFrequency(
        string value,
        out double frequency)
    {
        bool valid =
            double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out frequency) ||
            double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out frequency);

        return valid &&
               !double.IsNaN(frequency) &&
               !double.IsInfinity(frequency) &&
               frequency > 0;
    }

    private string DisplayValue(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "—"
            : value.Trim();
    }

    // ПЕРЕХОДЫ МЕЖДУ ОПЕРАЦИЯМИ
    private void GoToIndex_Click(
        object? sender,
        RoutedEventArgs e)
    {
        MainTabs.SelectedIndex = 1;
        OperationsTabs.SelectedIndex = 0;
    }

    private void GoToOffice_Click(
        object? sender,
        RoutedEventArgs e)
    {
        MainTabs.SelectedIndex = 1;
        OperationsTabs.SelectedIndex = 1;
    }

    private void GoToWork_Click(
        object? sender,
        RoutedEventArgs e)
    {
        MainTabs.SelectedIndex = 1;
        OperationsTabs.SelectedIndex = 2;
    }


   
    // ОТКРЫТИЕ ОКНА НАСТРОЕК
    private async void MainTabs_SelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, MainTabs))
            return;

        if (MainTabs == null || SettingsTab == null)
            return;

        if (_isOpeningSettings)
            return;

        if (MainTabs.SelectedItem == SettingsTab)
        {
            _isOpeningSettings = true;

            MainTabs.SelectedIndex = _lastMainTabIndex;

            try
            {
                var settings = new SettingsWindow((int)Width);

                int selectedWidth =
                    await settings.ShowDialog<int>(this);

                if (selectedWidth <= 0 ||
                    selectedWidth == (int)Width)
                    return;

                var confirm =
                    new ConfirmWidthWindow(selectedWidth);

                bool result =
                    await confirm.ShowDialog<bool>(this);

                if (result)
                    Width = selectedWidth;
            }
            finally
            {
                _isOpeningSettings = false;
            }

            return;
        }

        _lastMainTabIndex = MainTabs.SelectedIndex;
    }
}
