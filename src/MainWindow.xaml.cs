using System;
using System.Windows;
using System.Windows.Controls;

namespace DoW4CounterTrainer;

/// <summary>
/// Main window of the DoW IV counter trainer.
/// Hosts the counter matrix and the build timer.
/// </summary>
public partial class MainWindow : Window
{
    private readonly CounterDatabase _counterDatabase = new CounterDatabase();

    private readonly BuildTimer _buildTimer = new BuildTimer();

    public MainWindow()
    {
        InitializeComponent();

        _buildTimer.StepReached += BuildTimer_StepReached;
        _buildTimer.ElapsedTick += BuildTimer_ElapsedTick;

        PlayerFactionComboBox.ItemsSource = Enum.GetValues<Faction>();
        PlayerFactionComboBox.SelectedIndex = 0;

        BuildOrderComboBox.ItemsSource = _buildTimer.GetBuildOrderNames();
        BuildOrderComboBox.SelectedIndex = 0;
    }

    private void PlayerFactionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PlayerFactionComboBox.SelectedItem is Faction faction)
        {
            EnemyUnitComboBox.ItemsSource = _counterDatabase.GetKnownEnemyUnits(faction);
            EnemyUnitComboBox.SelectedIndex = 0;
        }
    }

    private void FindCounterButton_Click(object sender, RoutedEventArgs e)
    {
        if (PlayerFactionComboBox.SelectedItem is not Faction faction)
        {
            CounterResultTextBlock.Text = "Select a player faction.";
            return;
        }

        string enemyUnit = EnemyUnitComboBox.Text.Trim();

        if (string.IsNullOrEmpty(enemyUnit))
        {
            CounterResultTextBlock.Text = "Select or type an enemy unit.";
            return;
        }

        CounterResult result = _counterDatabase.GetCounter(faction, enemyUnit);

        CounterResultTextBlock.Text =
            "Counter unit: " + result.UnitName + Environment.NewLine +
            "Cost: " + result.Requisition + " requisition, " + result.Power + " power" + Environment.NewLine +
            "Why: " + result.Explanation;
    }

    private void BuildOrderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BuildOrderComboBox.SelectedItem is string orderName)
        {
            BuildStepsDataGrid.ItemsSource = _buildTimer.GetBuildOrder(orderName);
        }
    }

    private void StartTimerButton_Click(object sender, RoutedEventArgs e)
    {
        if (BuildOrderComboBox.SelectedItem is not string orderName)
        {
            TimerStatusTextBlock.Text = "Select a build order.";
            return;
        }

        StepLogTextBox.Clear();
        _buildTimer.StartTimer(orderName);

        if (_buildTimer.IsRunning)
        {
            TimerStatusTextBlock.Text = "Running: " + orderName + " · 0s elapsed";
        }
        else
        {
            TimerStatusTextBlock.Text = "No steps for the selected build order.";
        }
    }

    private void StopTimerButton_Click(object sender, RoutedEventArgs e)
    {
        _buildTimer.StopTimer();
        TimerStatusTextBlock.Text = "Timer stopped at " + _buildTimer.ElapsedSeconds + "s.";
    }

    private void BuildTimer_StepReached(object sender, BuildStepEventArgs e)
    {
        string time = FormatTime(e.Step.TimeSeconds);

        StepLogTextBox.AppendText("[" + time + "] " + e.Step.Action + " — " + e.Step.Resources + Environment.NewLine);
        StepLogTextBox.ScrollToEnd();
    }

    private void BuildTimer_ElapsedTick(object sender, EventArgs e)
    {
        if (_buildTimer.IsRunning)
        {
            TimerStatusTextBlock.Text =
                "Running: " + _buildTimer.CurrentOrder + " · " + _buildTimer.ElapsedSeconds + "s elapsed";
        }
        else
        {
            TimerStatusTextBlock.Text =
                "Finished: " + _buildTimer.CurrentOrder + " · " + _buildTimer.ElapsedSeconds + "s";
        }
    }

    private void Window_Closed(object sender, EventArgs e)
    {
        _buildTimer.StopTimer();
    }

    private static string FormatTime(int totalSeconds)
    {
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
