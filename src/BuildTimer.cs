using System;
using System.Collections.Generic;
using System.Windows.Threading;

namespace DoW4CounterTrainer;

/// <summary>
/// Build order timer for the trainer.
/// Runs a one second countdown and raises an event when a step is reached.
/// </summary>
public class BuildTimer
{
    private readonly DispatcherTimer _timer;

    private List<BuildStep> _steps = new List<BuildStep>();

    private int _nextStepIndex;

    private int _elapsedSeconds;

    public BuildTimer()
    {
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
    }

    /// <summary>
    /// Raised when the countdown reaches a build step.
    /// </summary>
    public event EventHandler<BuildStepEventArgs> StepReached;

    /// <summary>
    /// Raised every second while the timer runs.
    /// </summary>
    public event EventHandler ElapsedTick;

    public bool IsRunning
    {
        get { return _timer.IsEnabled; }
    }

    public int ElapsedSeconds
    {
        get { return _elapsedSeconds; }
    }

    public string CurrentOrder { get; private set; } = string.Empty;

    /// <summary>
    /// Returns the steps of a build order.
    /// </summary>
    public List<BuildStep> GetBuildOrder(string name)
    {
        List<BuildStep> steps = new List<BuildStep>();

        if (string.IsNullOrWhiteSpace(name))
        {
            return steps;
        }

        if (string.Equals(name, "Ork Waaagh! Rush", StringComparison.OrdinalIgnoreCase))
        {
            steps.Add(new BuildStep { TimeSeconds = 0, Action = "Build Boyz Hut", Resources = "150 requisition" });
            steps.Add(new BuildStep { TimeSeconds = 45, Action = "Build Mek Shop", Resources = "200 requisition, 25 power" });
            steps.Add(new BuildStep { TimeSeconds = 90, Action = "'Ere We Go!", Resources = "100 requisition, 50 power" });
            steps.Add(new BuildStep { TimeSeconds = 150, Action = "Waaagh!", Resources = "0 requisition, 0 power" });
            return steps;
        }

        if (string.Equals(name, "Space Marine Fast Tech", StringComparison.OrdinalIgnoreCase))
        {
            steps.Add(new BuildStep { TimeSeconds = 0, Action = "Build Barracks", Resources = "150 requisition" });
            steps.Add(new BuildStep { TimeSeconds = 40, Action = "Build Armoury", Resources = "175 requisition, 30 power" });
            steps.Add(new BuildStep { TimeSeconds = 95, Action = "Build Vehicle Bay", Resources = "250 requisition, 60 power" });
            steps.Add(new BuildStep { TimeSeconds = 160, Action = "Deploy Predator", Resources = "300 requisition, 90 power" });
            return steps;
        }

        return steps;
    }

    /// <summary>
    /// Returns the build order names known to the timer.
    /// </summary>
    public List<string> GetBuildOrderNames()
    {
        return new List<string>
        {
            "Ork Waaagh! Rush",
            "Space Marine Fast Tech"
        };
    }

    /// <summary>
    /// Starts the countdown for the selected build order.
    /// </summary>
    public void StartTimer(string buildOrderName)
    {
        StopTimer();

        _steps = GetBuildOrder(buildOrderName);
        CurrentOrder = buildOrderName;
        _elapsedSeconds = 0;
        _nextStepIndex = 0;

        if (_steps.Count == 0)
        {
            return;
        }

        _timer.Start();
        RaiseDueSteps();
    }

    /// <summary>
    /// Stops the countdown.
    /// </summary>
    public void StopTimer()
    {
        _timer.Stop();
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        _elapsedSeconds++;
        RaiseDueSteps();

        if (_nextStepIndex >= _steps.Count)
        {
            _timer.Stop();
        }

        ElapsedTick?.Invoke(this, EventArgs.Empty);
    }

    private void RaiseDueSteps()
    {
        while (_nextStepIndex < _steps.Count && _steps[_nextStepIndex].TimeSeconds <= _elapsedSeconds)
        {
            StepReached?.Invoke(this, new BuildStepEventArgs(_steps[_nextStepIndex]));
            _nextStepIndex++;
        }
    }
}

/// <summary>
/// Event data for a reached build step.
/// </summary>
public class BuildStepEventArgs : EventArgs
{
    public BuildStepEventArgs(BuildStep step)
    {
        Step = step;
    }

    public BuildStep Step { get; }
}
