using System.Collections.ObjectModel;
using System.Windows.Threading;
using ClaudeCertStudio.Models;

namespace ClaudeCertStudio.ViewModels;

public enum SimulatorPhase
{
    Setup,
    Active,
    Review,
    Report,
    AnswerReview
}

public sealed class SimOptionVm : ObservableObject
{
    private bool _isSelected;
    private bool _isStriked;
    private bool _showResult;
    private bool _isCorrectChoice;

    public string Id { get; init; } = "";
    public string Text { get; init; } = "";
    public string Explanation { get; init; } = "";
    public bool IsMulti { get; init; }

    public bool IsSelected { get => _isSelected; set { if (SetProperty(ref _isSelected, value)) { OnPropertyChanged(nameof(IsWrongSelection)); OnPropertyChanged(nameof(IsRightSelection)); } } }
    public bool IsStriked { get => _isStriked; set => SetProperty(ref _isStriked, value); }
    public bool ShowResult { get => _showResult; set { if (SetProperty(ref _showResult, value)) { OnPropertyChanged(nameof(IsWrongSelection)); OnPropertyChanged(nameof(IsRightSelection)); } } }
    public bool IsCorrectChoice { get => _isCorrectChoice; set { if (SetProperty(ref _isCorrectChoice, value)) { OnPropertyChanged(nameof(IsWrongSelection)); OnPropertyChanged(nameof(IsRightSelection)); } } }

    public bool IsRightSelection => ShowResult && IsCorrectChoice;
    public bool IsWrongSelection => ShowResult && IsSelected && !IsCorrectChoice;
}

public sealed class SimQuestionItem : ObservableObject
{
    private bool _isFlagged;
    private bool _isCurrent;
    private string _highlightNote = "";

    public int Number { get; init; }
    public int Index => Number - 1;
    public Question Question { get; init; } = new();
    public ObservableCollection<SimOptionVm> Options { get; } = new();

    public bool IsFlagged { get => _isFlagged; set { if (SetProperty(ref _isFlagged, value)) OnPropertyChanged(nameof(StatusLabel)); } }
    public bool IsCurrent { get => _isCurrent; set => SetProperty(ref _isCurrent, value); }
    public string HighlightNote { get => _highlightNote; set => SetProperty(ref _highlightNote, value); }

    public bool IsAnswered => Options.Any(o => o.IsSelected);
    public bool IsComplete => Options.Count(o => o.IsSelected) == Question.SelectCount;
    public bool IsCorrect => Question.IsCorrectSelection(Options.Where(o => o.IsSelected).Select(o => o.Id));
    public string SelectedDisplay => IsAnswered ? string.Join(", ", Options.Where(o => o.IsSelected).Select(o => o.Id).OrderBy(x => x)) : "—";
    public string StatusLabel => IsFlagged ? "Flagged" : (IsAnswered ? "Answered" : "Incomplete");

    public void NotifySelectionChanged()
    {
        OnPropertyChanged(nameof(IsAnswered));
        OnPropertyChanged(nameof(IsComplete));
        OnPropertyChanged(nameof(SelectedDisplay));
        OnPropertyChanged(nameof(StatusLabel));
        OnPropertyChanged(nameof(IsCorrect));
    }

    public void ApplyReviewResults()
    {
        foreach (var opt in Options)
        {
            opt.IsCorrectChoice = Question.CorrectOptionIds.Contains(opt.Id, StringComparer.OrdinalIgnoreCase);
            opt.ShowResult = true;
        }
        OnPropertyChanged(nameof(IsCorrect));
    }
}

public sealed class ExamSimulatorViewModel : ObservableObject
{
    private readonly MainViewModel _parent;
    private readonly DispatcherTimer _timer;
    private SimulatorPhase _phase = SimulatorPhase.Setup;
    private string _selectedPreset = "Full"; // Full | Half | Quick | Domain
    private string _selectedDomainId = "D1";
    private bool _strictMode = true;
    private bool _isPaused;
    private bool _hideTimer;
    private bool _isNavigatorOpen;
    private bool _isWhiteboardOpen;
    private bool _isHighContrastExam;
    private double _examFontSize = 14;
    private int _currentIndex;
    private int _remainingSeconds;
    private int _totalAllocatedSeconds;
    private int _elapsedSeconds;
    private string _reviewFilter = "All";
    private ExamAttemptRecord? _lastReport;
    private int _reportPassThreshold = 720;
    private string _examTitle = "";
    private string _examCode = "";
    private string _sessionModeLabel = "Full Simulation";

    public ObservableCollection<SimQuestionItem> Items { get; } = new();
    public ObservableCollection<SimQuestionItem> FilteredReviewItems { get; } = new();
    public ObservableCollection<DomainInfo> SetupDomains { get; } = new();
    public ObservableCollection<DomainScoreSummary> ReportDomains { get; } = new();

    public SimulatorPhase Phase
    {
        get => _phase;
        private set
        {
            if (SetProperty(ref _phase, value))
            {
                OnPropertyChanged(nameof(IsSetup));
                OnPropertyChanged(nameof(IsActive));
                OnPropertyChanged(nameof(IsReview));
                OnPropertyChanged(nameof(IsReport));
                OnPropertyChanged(nameof(IsAnswerReview));
                OnPropertyChanged(nameof(IsFullScreenExamChrome));
            }
        }
    }

    public bool IsSetup => Phase == SimulatorPhase.Setup;
    public bool IsActive => Phase == SimulatorPhase.Active;
    public bool IsReview => Phase == SimulatorPhase.Review;
    public bool IsReport => Phase == SimulatorPhase.Report;
    public bool IsAnswerReview => Phase == SimulatorPhase.AnswerReview;
    public bool IsFullScreenExamChrome => Phase is SimulatorPhase.Active or SimulatorPhase.Review or SimulatorPhase.AnswerReview;

    public string SelectedPreset { get => _selectedPreset; set { if (SetProperty(ref _selectedPreset, value)) OnPropertyChanged(nameof(IsDomainPreset)); } }
    public bool IsDomainPreset => SelectedPreset == "Domain";
    public string SelectedDomainId { get => _selectedDomainId; set => SetProperty(ref _selectedDomainId, value); }
    public bool StrictMode { get => _strictMode; set => SetProperty(ref _strictMode, value); }
    public bool IsPaused { get => _isPaused; set { if (SetProperty(ref _isPaused, value)) OnPropertyChanged(nameof(PauseButtonText)); } }
    public string PauseButtonText => IsPaused ? "Resume" : "Pause";
    public bool HideTimer { get => _hideTimer; set => SetProperty(ref _hideTimer, value); }
    public bool IsNavigatorOpen { get => _isNavigatorOpen; set => SetProperty(ref _isNavigatorOpen, value); }
    public bool IsWhiteboardOpen { get => _isWhiteboardOpen; set => SetProperty(ref _isWhiteboardOpen, value); }
    public bool IsHighContrastExam { get => _isHighContrastExam; set => SetProperty(ref _isHighContrastExam, value); }
    public double ExamFontSize { get => _examFontSize; set => SetProperty(ref _examFontSize, Math.Clamp(value, 12, 20)); }
    public string ExamTitle { get => _examTitle; private set => SetProperty(ref _examTitle, value); }
    public string ExamCode { get => _examCode; private set => SetProperty(ref _examCode, value); }
    public string SessionModeLabel { get => _sessionModeLabel; private set => SetProperty(ref _sessionModeLabel, value); }

    public int CurrentIndex
    {
        get => _currentIndex;
        private set
        {
            if (value < 0 || value >= Items.Count) return;
            if (_currentIndex >= 0 && _currentIndex < Items.Count) Items[_currentIndex].IsCurrent = false;
            _currentIndex = value;
            Items[_currentIndex].IsCurrent = true;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CurrentItem));
            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(CanGoBack));
            OnPropertyChanged(nameof(CanGoNext));
            OnPropertyChanged(nameof(NextButtonLabel));
        }
    }

    public SimQuestionItem? CurrentItem => Items.Count > 0 && _currentIndex >= 0 && _currentIndex < Items.Count ? Items[_currentIndex] : null;
    public string ProgressText => Items.Count == 0 ? "" : $"Question {CurrentIndex + 1} of {Items.Count}";
    public bool CanGoBack => CurrentIndex > 0;
    public bool CanGoNext => CurrentIndex < Items.Count - 1;
    public string NextButtonLabel => CurrentIndex == Items.Count - 1 ? "Review & Submit" : "Next";

    public int AnsweredCount => Items.Count(i => i.IsAnswered);
    public int UnansweredCount => Items.Count(i => !i.IsAnswered);
    public int FlaggedCount => Items.Count(i => i.IsFlagged);

    public string TimeRemainingText => TimeSpan.FromSeconds(Math.Max(0, _remainingSeconds))
        .ToString(_remainingSeconds >= 3600 ? @"h\:mm\:ss" : @"mm\:ss");
    public bool IsTimeLow => _remainingSeconds > 0 && _remainingSeconds <= 300;
    public double ScoreMarkerRatio => _lastReport == null ? 0.69 : Math.Clamp((_lastReport.ScaledScore - 100.0) / 900.0, 0, 1);
    public ExamAttemptRecord? LastReport { get => _lastReport; private set { SetProperty(ref _lastReport, value); OnPropertyChanged(nameof(ScoreMarkerRatio)); } }
    public int ReportPassThreshold { get => _reportPassThreshold; private set => SetProperty(ref _reportPassThreshold, value); }
    public string ReviewFilter { get => _reviewFilter; set { if (SetProperty(ref _reviewFilter, value)) RefreshReviewFilter(); } }

    public RelayCommand StartExamCommand { get; }
    public RelayCommand PrevCommand { get; }
    public RelayCommand NextCommand { get; }
    public RelayCommand ToggleFlagCommand { get; }
    public RelayCommand ToggleNavigatorCommand { get; }
    public RelayCommand ToggleWhiteboardCommand { get; }
    public RelayCommand ToggleTimerCommand { get; }
    public RelayCommand TogglePauseCommand { get; }
    public RelayCommand ToggleContrastCommand { get; }
    public RelayCommand IncreaseFontCommand { get; }
    public RelayCommand DecreaseFontCommand { get; }
    public RelayCommand OpenReviewCommand { get; }
    public RelayCommand ResumeActiveCommand { get; }
    public RelayCommand ConfirmSubmitCommand { get; }
    public RelayCommand ConfirmExitCommand { get; }
    public RelayCommand JumpToCommand { get; }
    public RelayCommand ToggleOptionCommand { get; }
    public RelayCommand ToggleStrikeCommand { get; }
    public RelayCommand SetPresetCommand { get; }
    public RelayCommand SetReviewFilterCommand { get; }
    public RelayCommand StartAnswerReviewCommand { get; }
    public RelayCommand BackToReportCommand { get; }
    public RelayCommand ReturnToSetupCommand { get; }

    public ExamSimulatorViewModel(MainViewModel parent)
    {
        _parent = parent;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += TimerOnTick;

        StartExamCommand = new RelayCommand(StartExam);
        PrevCommand = new RelayCommand(() => { if (CanGoBack) CurrentIndex--; });
        NextCommand = new RelayCommand(() =>
        {
            if (CanGoNext) CurrentIndex++;
            else if (Phase == SimulatorPhase.Active) OpenReview();
        });
        ToggleFlagCommand = new RelayCommand(() =>
        {
            if (CurrentItem == null) return;
            CurrentItem.IsFlagged = !CurrentItem.IsFlagged;
            NotifyCounts();
        });
        ToggleNavigatorCommand = new RelayCommand(() => IsNavigatorOpen = !IsNavigatorOpen);
        ToggleWhiteboardCommand = new RelayCommand(() => IsWhiteboardOpen = !IsWhiteboardOpen);
        ToggleTimerCommand = new RelayCommand(() => HideTimer = !HideTimer);
        TogglePauseCommand = new RelayCommand(() =>
        {
            if (StrictMode) return;
            IsPaused = !IsPaused;
        });
        ToggleContrastCommand = new RelayCommand(() => IsHighContrastExam = !IsHighContrastExam);
        IncreaseFontCommand = new RelayCommand(() => ExamFontSize += 1);
        DecreaseFontCommand = new RelayCommand(() => ExamFontSize -= 1);
        OpenReviewCommand = new RelayCommand(OpenReview);
        ResumeActiveCommand = new RelayCommand(() => Phase = SimulatorPhase.Active);
        ConfirmSubmitCommand = new RelayCommand(RequestSubmit);
        ConfirmExitCommand = new RelayCommand(RequestExit);
        JumpToCommand = new RelayCommand(p =>
        {
            if (p is int idx) { CurrentIndex = idx; IsNavigatorOpen = false; if (Phase == SimulatorPhase.Review) Phase = SimulatorPhase.Active; }
        });
        ToggleOptionCommand = new RelayCommand(p => { if (p is SimOptionVm opt && Phase == SimulatorPhase.Active) SelectOption(opt); });
        ToggleStrikeCommand = new RelayCommand(p => { if (p is SimOptionVm opt) opt.IsStriked = !opt.IsStriked; });
        SetPresetCommand = new RelayCommand(p => { if (p is string s) SelectedPreset = s; });
        SetReviewFilterCommand = new RelayCommand(p => { if (p is string s) ReviewFilter = s; });
        StartAnswerReviewCommand = new RelayCommand(() => { CurrentIndex = 0; Phase = SimulatorPhase.AnswerReview; });
        BackToReportCommand = new RelayCommand(() => Phase = SimulatorPhase.Report);
        ReturnToSetupCommand = new RelayCommand(() => { _timer.Stop(); IsWhiteboardOpen = false; IsNavigatorOpen = false; Phase = SimulatorPhase.Setup; });
    }

    public void RefreshSetupDomains(ExamBlueprint? blueprint)
    {
        SetupDomains.Clear();
        if (blueprint == null) return;
        foreach (var d in blueprint.Domains) SetupDomains.Add(d);
        if (SetupDomains.Count > 0 && SetupDomains.All(d => d.Id != SelectedDomainId))
            SelectedDomainId = SetupDomains[0].Id;
    }

    public void LaunchQuickPreset(string preset)
    {
        SelectedPreset = preset;
        StartExam();
    }

    private void StartExam()
    {
        var bp = _parent.ActiveBlueprint;
        if (bp == null) return;
        var pool = _parent.ActiveExamQuestions.ToList();
        if (pool.Count == 0) return;

        var rng = new Random();
        List<Question> picked;
        int minutes;

        switch (SelectedPreset)
        {
            case "Quick":
                picked = pool.OrderBy(_ => rng.Next()).Take(Math.Min(15, pool.Count)).ToList();
                minutes = 26;
                SessionModeLabel = "Quick 15-Q Sprint";
                break;
            case "Half":
                picked = pool.OrderBy(_ => rng.Next()).Take(Math.Min(35, pool.Count)).ToList();
                minutes = 60;
                SessionModeLabel = "Half Mock (35 Qs)";
                break;
            case "Domain":
                picked = pool.Where(q => q.DomainId == SelectedDomainId).OrderBy(_ => rng.Next()).ToList();
                if (picked.Count == 0) picked = pool.Take(10).ToList();
                minutes = Math.Max(15, (int)Math.Ceiling(picked.Count * 1.75));
                SessionModeLabel = $"Domain Drill · {SelectedDomainId}";
                break;
            default:
                picked = pool.OrderBy(_ => rng.Next()).ToList();
                minutes = bp.TimeLimitMinutes;
                SessionModeLabel = "Full Pearson VUE Simulation";
                break;
        }

        Items.Clear();
        for (int i = 0; i < picked.Count; i++)
        {
            var q = picked[i];
            var item = new SimQuestionItem { Number = i + 1, Question = q };
            foreach (var o in q.Options)
            {
                item.Options.Add(new SimOptionVm
                {
                    Id = o.Id,
                    Text = o.Text,
                    IsMulti = q.IsMultiSelect,
                    Explanation = q.OptionExplanations.TryGetValue(o.Id, out var exp) ? exp : ""
                });
            }
            Items.Add(item);
        }

        ExamCode = bp.ExamCode;
        ExamTitle = $"{bp.ExamCode}: {bp.Title}";
        ReportPassThreshold = bp.PassingScore;
        _totalAllocatedSeconds = minutes * 60;
        _remainingSeconds = _totalAllocatedSeconds;
        _elapsedSeconds = 0;
        IsPaused = false;
        HideTimer = false;
        IsNavigatorOpen = false;
        IsWhiteboardOpen = false;

        _currentIndex = -1;
        CurrentIndex = 0;
        NotifyCounts();
        OnPropertyChanged(nameof(TimeRemainingText));
        OnPropertyChanged(nameof(IsTimeLow));
        Phase = SimulatorPhase.Active;
        _timer.Start();
    }

    private void SelectOption(SimOptionVm opt)
    {
        if (CurrentItem == null) return;
        opt.IsStriked = false;
        if (CurrentItem.Question.IsMultiSelect)
        {
            if (opt.IsSelected)
            {
                opt.IsSelected = false;
            }
            else if (CurrentItem.Options.Count(o => o.IsSelected) < CurrentItem.Question.SelectCount)
            {
                opt.IsSelected = true;
            }
            else
            {
                _parent.ShowToast($"Select up to {CurrentItem.Question.SelectCount} options for this item.");
            }
        }
        else
        {
            foreach (var other in CurrentItem.Options)
                other.IsSelected = ReferenceEquals(other, opt);
        }
        CurrentItem.NotifySelectionChanged();
        NotifyCounts();
    }

    private void OpenReview()
    {
        IsNavigatorOpen = false;
        RefreshReviewFilter();
        NotifyCounts();
        Phase = SimulatorPhase.Review;
    }

    private void RefreshReviewFilter()
    {
        FilteredReviewItems.Clear();
        IEnumerable<SimQuestionItem> seq = ReviewFilter switch
        {
            "Flagged" => Items.Where(i => i.IsFlagged),
            "Unanswered" => Items.Where(i => !i.IsAnswered),
            _ => Items
        };
        foreach (var i in seq) FilteredReviewItems.Add(i);
    }

    private void RequestSubmit()
    {
        var msg = UnansweredCount > 0
            ? $"You have {UnansweredCount} unanswered question(s) and {FlaggedCount} flagged item(s). Submit exam and generate your score report?"
            : $"Submit all {Items.Count} answers and view your Pearson VUE–style score report?";
        _parent.ShowConfirm("End Exam & Score Report", msg, "Submit Exam", () => SubmitExam());
    }

    private void RequestExit()
    {
        _parent.ShowConfirm("Exit Practice Exam?", "Your in-progress exam session will be discarded without recording a score.", "Exit Exam", () =>
        {
            _timer.Stop();
            IsWhiteboardOpen = false;
            IsNavigatorOpen = false;
            Phase = SimulatorPhase.Setup;
        }, isDanger: true);
    }

    public void SubmitExam()
    {
        _timer.Stop();
        IsWhiteboardOpen = false;
        IsNavigatorOpen = false;

        int correct = 0;
        foreach (var item in Items)
        {
            item.ApplyReviewResults();
            bool ok = item.IsCorrect;
            if (ok) correct++;
            _parent.RecordQuestionOutcome(item.Question.Id, ok);
        }

        int scaled = Items.Count == 0 ? 100 : (int)Math.Round(100 + 900.0 * correct / Items.Count);
        var bp = _parent.Blueprints.FirstOrDefault(b => b.ExamCode == ExamCode);
        var breakdown = new List<DomainScoreSummary>();

        foreach (var grp in Items.GroupBy(i => i.Question.DomainId).OrderBy(g => g.Key))
        {
            var dom = bp?.Domains.FirstOrDefault(d => d.Id == grp.Key);
            breakdown.Add(new DomainScoreSummary
            {
                DomainId = grp.Key,
                DomainName = dom?.Name ?? grp.First().Question.DomainName,
                WeightPercent = dom?.WeightPercent ?? 0,
                Correct = grp.Count(i => i.IsCorrect),
                Total = grp.Count()
            });
        }

        var record = new ExamAttemptRecord
        {
            ExamCode = ExamCode,
            ModeLabel = SessionModeLabel,
            CompletedUtc = DateTime.UtcNow,
            TotalQuestions = Items.Count,
            CorrectCount = correct,
            ScaledScore = scaled,
            Passed = scaled >= ReportPassThreshold,
            DurationSeconds = _elapsedSeconds,
            DomainBreakdown = breakdown
        };

        LastReport = record;
        ReportDomains.Clear();
        foreach (var d in breakdown) ReportDomains.Add(d);

        _parent.SaveExamRecord(record);
        Phase = SimulatorPhase.Report;
    }

    private void TimerOnTick(object? sender, EventArgs e)
    {
        if (Phase is not (SimulatorPhase.Active or SimulatorPhase.Review)) return;
        if (IsPaused) return;
        _elapsedSeconds++;
        _remainingSeconds--;
        OnPropertyChanged(nameof(TimeRemainingText));
        OnPropertyChanged(nameof(IsTimeLow));
        if (_remainingSeconds <= 0)
        {
            _timer.Stop();
            _parent.ShowToast("Time expired — exam submitted automatically.");
            SubmitExam();
        }
    }

    private void NotifyCounts()
    {
        OnPropertyChanged(nameof(AnsweredCount));
        OnPropertyChanged(nameof(UnansweredCount));
        OnPropertyChanged(nameof(FlaggedCount));
    }
}
