using Comp_Inter_Lab8.Lexer;
using Comp_Inter_Lab8.Logic;
using Comp_Inter_Lab8.Models;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;

namespace Lab8_CircuitInterpreter;

public partial class MainWindow : Window
{
    private readonly CircuitLexer _circuitLexer = new();
    private readonly CircuitSutParser _circuitParser = new();
    private readonly CircuitTreeTextBuilder _circuitTreeTextBuilder = new();
    private readonly CircuitInterpreter _circuitInterpreter = new();
    private readonly ObservableCollection<SutStep> _circuitSteps = new();

    public MainWindow()
    {
        InitializeComponent();
        CircuitStepsGrid.ItemsSource = _circuitSteps;
    }

    // --- Обработчики событий (должны быть private или public, но НЕ protected/internal) ---

    private void LoadCircuitFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Текст|*.txt|Схемы|*.sch;*.cir|Все|*.*"
        };

        if (dlg.ShowDialog() == true)
        {
            try
            {
                CircuitInputTextBox.Text = File.ReadAllText(dlg.FileName);
                CircuitErrorsTextBox.Clear();
            }
            catch (Exception ex)
            {
                CircuitErrorsTextBox.Text = $"Ошибка чтения: {ex.Message}";
            }
        }
    }

    private void RunCircuitInterpreter_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _circuitSteps.Clear();
            CircuitParseTreeTextBox.Clear();
            CircuitSyntaxTreeTextBox.Clear();
            CircuitResultTextBox.Clear();
            CircuitErrorsTextBox.Clear();

            string source = CircuitInputTextBox.Text ?? "";
            if (string.IsNullOrWhiteSpace(source))
            {
                CircuitErrorsTextBox.Text = "Введите код схемы.";
                return;
            }

            var tokens = _circuitLexer.Tokenize(source);
            bool ok = _circuitParser.Parse(tokens);

            foreach (var step in _circuitParser.Steps)
                _circuitSteps.Add(step);

            if (_circuitParser.CircuitRoot != null)
            {
                CircuitParseTreeTextBox.Text = _circuitTreeTextBuilder.Build(_circuitParser.CircuitRoot);
                CircuitSyntaxTreeTextBox.Text = _circuitTreeTextBuilder.Build(_circuitParser.CircuitRoot);

                try
                {
                    CircuitResultTextBox.Text = _circuitInterpreter.Interpret(_circuitParser.CircuitRoot);
                }
                catch (Exception interpEx)
                {
                    CircuitResultTextBox.Text = $"Ошибка интерпретации: {interpEx.Message}";
                }
            }

            // Обработка ошибок (адаптирована под возможные названия свойств)
            if (_circuitParser.HasErrors || !ok)
            {
                CircuitErrorsTextBox.Foreground = System.Windows.Media.Brushes.Red;
                CircuitErrorsTextBox.Text = "Обнаружены ошибки при разборе.";

                // Если есть свойство Errors, выводим детали:
                // if (_circuitParser.Errors != null) 
                //    CircuitErrorsTextBox.Text += "\n" + string.Join("\n", _circuitParser.Errors);
            }
            else
            {
                CircuitErrorsTextBox.Foreground = System.Windows.Media.Brushes.Green;
                CircuitErrorsTextBox.Text = "Успешно.";
            }
        }
        catch (Exception ex)
        {
            CircuitErrorsTextBox.Text = $"Критическая ошибка: {ex.Message}";
        }
    }
}