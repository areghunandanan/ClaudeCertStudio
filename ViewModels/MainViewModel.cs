using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Threading;
using ClaudeCertStudio.Models;
using ClaudeCertStudio.Services;
using Microsoft.Win32;

namespace ClaudeCertStudio.ViewModels;

public enum AppPage
{
    Dashboard,
    Study,
    Browser,
    Flashcards,
    Simulator,
    Analytics,
    Export
}

public sealed class StudyOptionVm : ObservableObject
{
    private bool _isSelected;
    private bool _isChecked;
    private bool _isCorrectChoice;

    public string Id { get; init; } = "";
    public string Text { get; init; } = "";
    public string Explanation { get; init; } = "";
    public bool IsSelected { get => _isSelected; set { if (SetProperty(ref _isSelected, value)) { OnPropertyChanged(nameof(IsWrongSelection)); OnPropertyChanged(nameof(IsRightSelection)); } } }
    public bool IsChecked { get => _isChecked; set { if (SetProperty(ref _isChecked, value)) { OnPropertyChanged(nameof(IsWrongSelection)); OnPropertyChanged(nameof(IsRightSelection)); } } }
    public bool IsCorrectChoice { get => _isCorrectChoice; set { if (SetProperty(ref _isCorrectChoice, value)) { OnPropertyChanged(nameof(IsWrongSelection)); OnPropertyChanged(nameof(IsRightSelection)); } } }
    public bool IsRightSelection => IsChecked && IsCorrectChoice;
    public bool IsWrongSelection => IsChecked && IsSelected && !IsCorrectChoice;
}

public sealed class MainViewModel : ObservableObject
{
    private readonly DataService _dataService = new();
    private readonly DispatcherTimer _toastTimer;
    private readonly UserState _userState;

    private AppPage _currentPage = AppPage.Dashboard;
    private string _activeExamCode = "CCAO-F";
    private string _activeTheme = ThemeService.Lavender;
    private string _searchQuery = "";
    private string _browserDomainFilter = "All";
    private string _browserDifficultyFilter = "All";
    private string _browserStatusFilter = "All";
    private Question? _selectedBrowserQuestion;
    private string _studyFilterMode = "All"; // All | Weak | Bookmarked | Domain
    private string _studyDomainFilter = "All";
    private int _studyIndex;
    private bool _studyAnswerRevealed;
    private bool _studyLastCorrect;
    private string _studyPersonalNote = "";
    private int _flashIndex;
    private bool _flashFlipped;
    private string _exportScope = "ActiveExam"; // ActiveExam | AllExams | Bookmarked | Weak
    private string _toastMessage = "";
    private bool _isToastVisible;
    private bool _isModalOpen;
    private string _modalTitle = "";
    private string _modalMessage = "";
    private string _modalConfirmText = "Confirm";
    private bool _modalIsDanger;
    private Action? _modalConfirmAction;

    public List<ExamBlueprint> Blueprints { get; }
    public List<Question> AllQuestions { get; } = new();
    public ExamSimulatorViewModel Simulator { get; }

    public ObservableCollection<Question> FilteredBrowserQuestions { get; } = new();
    public ObservableCollection<string> DomainFilterChoices { get; } = new();
    public ObservableCollection<DomainScoreSummary> DashboardDomainSummaries { get; } = new();
    public ObservableCollection<ExamAttemptRecord> RecentHistory { get; } = new();
    public ObservableCollection<Question> StudyDeck { get; } = new();
    public ObservableCollection<StudyOptionVm> StudyOptions { get; } = new();
    public ObservableCollection<Question> FlashDeck { get; } = new();

    public AppPage CurrentPage
    {
        get => _currentPage;
        set
        {
            if (SetProperty(ref _currentPage, value))
            {
                OnPropertyChanged(nameof(IsDashboard));
                OnPropertyChanged(nameof(IsStudy));
                OnPropertyChanged(nameof(IsBrowser));
                OnPropertyChanged(nameof(IsFlashcards));
                OnPropertyChanged(nameof(IsSimulator));
                OnPropertyChanged(nameof(IsAnalytics));
                OnPropertyChanged(nameof(IsExport));
                OnPropertyChanged(nameof(IsShellVisible));
                if (value == AppPage.Dashboard || value == AppPage.Analytics) RefreshAnalytics();
            }
        }
    }

    public bool IsDashboard { get => CurrentPage == AppPage.Dashboard; set { if (value) CurrentPage = AppPage.Dashboard; } }
    public bool IsStudy { get => CurrentPage == AppPage.Study; set { if (value) CurrentPage = AppPage.Study; } }
    public bool IsBrowser { get => CurrentPage == AppPage.Browser; set { if (value) CurrentPage = AppPage.Browser; } }
    public bool IsFlashcards { get => CurrentPage == AppPage.Flashcards; set { if (value) CurrentPage = AppPage.Flashcards; } }
    public bool IsSimulator { get => CurrentPage == AppPage.Simulator; set { if (value) CurrentPage = AppPage.Simulator; } }
    public bool IsAnalytics { get => CurrentPage == AppPage.Analytics; set { if (value) CurrentPage = AppPage.Analytics; } }
    public bool IsExport { get => CurrentPage == AppPage.Export; set { if (value) CurrentPage = AppPage.Export; } }
    public bool IsShellVisible => !(IsSimulator && Simulator.IsFullScreenExamChrome);

    public string ActiveExamCode
    {
        get => _activeExamCode;
        set
        {
            if (SetProperty(ref _activeExamCode, value))
            {
                _userState.ActiveExamCode = value;
                _dataService.SaveUserState(_userState);
                OnPropertyChanged(nameof(ActiveBlueprint));
                OnPropertyChanged(nameof(IsCcaoActive));
                OnPropertyChanged(nameof(IsCcdvActive));
                OnPropertyChanged(nameof(ActiveExamQuestionCount));
                RefreshDomainFilters();
                RefreshBrowser();
                BuildStudyDeck();
                BuildFlashDeck();
                RefreshAnalytics();
                Simulator.RefreshSetupDomains(ActiveBlueprint);
            }
        }
    }

    public bool IsCcaoActive => ActiveExamCode == "CCAO-F";
    public bool IsCcdvActive => ActiveExamCode == "CCDV-F";
    public ExamBlueprint? ActiveBlueprint => Blueprints.FirstOrDefault(b => b.ExamCode == ActiveExamCode);
    public IEnumerable<Question> ActiveExamQuestions => AllQuestions.Where(q => q.ExamCode == ActiveExamCode);
    public int ActiveExamQuestionCount => ActiveExamQuestions.Count();
    public int TotalBankCount => AllQuestions.Count;

    public string ActiveTheme
    {
        get => _activeTheme;
        set
        {
            if (SetProperty(ref _activeTheme, value))
            {
                ThemeService.ApplyTheme(value);
                _userState.Theme = value;
                _dataService.SaveUserState(_userState);
                OnPropertyChanged(nameof(IsLavenderTheme));
                OnPropertyChanged(nameof(IsAzureTheme));
                OnPropertyChanged(nameof(ThemeLabel));
            }
        }
    }
    public bool IsLavenderTheme => ActiveTheme == ThemeService.Lavender;
    public bool IsAzureTheme => ActiveTheme == ThemeService.Azure;
    public string ThemeLabel => IsLavenderTheme ? "Lavender" : "Sky Azure";

    // KPI Properties
    public int AnsweredUniqueCount => ActiveExamQuestions.Count(q => _userState.ProgressByQuestionId.TryGetValue(q.Id, out var p) && p.Attempts > 0);
    public int BookmarkedCount => ActiveExamQuestions.Count(q => _userState.ProgressByQuestionId.TryGetValue(q.Id, out var p) && p.IsBookmarked);
    public int WeakCount => ActiveExamQuestions.Count(q => _userState.ProgressByQuestionId.TryGetValue(q.Id, out var p) && p.NeedsReview);
    public double AccuracyPercent
    {
        get
        {
            var progs = ActiveExamQuestions.Select(q => _userState.ProgressByQuestionId.GetValueOrDefault(q.Id)).Where(p => p != null && p.Attempts > 0).ToList();
            int total = progs.Sum(p => p!.Attempts);
            int right = progs.Sum(p => p!.CorrectCount);
            return total == 0 ? 0 : Math.Round(100.0 * right / total, 0);
        }
    }
    public int EstimatedReadinessScore => AnsweredUniqueCount == 0 ? 0 : (int)Math.Round(100 + 900.0 * (AccuracyPercent / 100.0));
    public string ReadinessBadge => AnsweredUniqueCount == 0 ? "Start studying" : (EstimatedReadinessScore >= 720 ? "Exam Ready" : "Building Mastery");

    // Browser Filters
    public string SearchQuery { get => _searchQuery; set { if (SetProperty(ref _searchQuery, value)) RefreshBrowser(); } }
    public string BrowserDomainFilter { get => _browserDomainFilter; set { if (SetProperty(ref _browserDomainFilter, value)) RefreshBrowser(); } }
    public string BrowserDifficultyFilter { get => _browserDifficultyFilter; set { if (SetProperty(ref _browserDifficultyFilter, value)) RefreshBrowser(); } }
    public string BrowserStatusFilter { get => _browserStatusFilter; set { if (SetProperty(ref _browserStatusFilter, value)) RefreshBrowser(); } }
    public Question? SelectedBrowserQuestion
    {
        get => _selectedBrowserQuestion;
        set
        {
            if (SetProperty(ref _selectedBrowserQuestion, value))
            {
                OnPropertyChanged(nameof(IsSelectedBrowserBookmarked));
                OnPropertyChanged(nameof(SelectedBrowserNote));
            }
        }
    }
    public bool IsSelectedBrowserBookmarked => SelectedBrowserQuestion != null && IsBookmarked(SelectedBrowserQuestion.Id);
    public string SelectedBrowserNote
    {
        get => SelectedBrowserQuestion != null && _userState.ProgressByQuestionId.TryGetValue(SelectedBrowserQuestion.Id, out var p) ? p.PersonalNote : "";
        set
        {
            if (SelectedBrowserQuestion == null) return;
            var p = GetOrCreateProgress(SelectedBrowserQuestion.Id);
            p.PersonalNote = value;
            _dataService.SaveUserState(_userState);
            OnPropertyChanged();
        }
    }

    // Study Mode
    public string StudyFilterMode { get => _studyFilterMode; set { if (SetProperty(ref _studyFilterMode, value)) BuildStudyDeck(); } }
    public string StudyDomainFilter { get => _studyDomainFilter; set { if (SetProperty(ref _studyDomainFilter, value)) BuildStudyDeck(); } }
    public Question? CurrentStudyQuestion => StudyDeck.Count > 0 && _studyIndex >= 0 && _studyIndex < StudyDeck.Count ? StudyDeck[_studyIndex] : null;
    public string StudyProgressText => StudyDeck.Count == 0 ? "0 / 0" : $"{_studyIndex + 1} / {StudyDeck.Count}";
    public bool StudyAnswerRevealed { get => _studyAnswerRevealed; private set => SetProperty(ref _studyAnswerRevealed, value); }
    public bool StudyLastCorrect { get => _studyLastCorrect; private set => SetProperty(ref _studyLastCorrect, value); }
    public bool IsStudyBookmarked => CurrentStudyQuestion != null && IsBookmarked(CurrentStudyQuestion.Id);
    public string StudyPersonalNote
    {
        get => _studyPersonalNote;
        set
        {
            if (SetProperty(ref _studyPersonalNote, value) && CurrentStudyQuestion != null)
            {
                GetOrCreateProgress(CurrentStudyQuestion.Id).PersonalNote = value;
                _dataService.SaveUserState(_userState);
            }
        }
    }

    // Flashcards
    public Question? CurrentFlashcard => FlashDeck.Count > 0 && _flashIndex >= 0 && _flashIndex < FlashDeck.Count ? FlashDeck[_flashIndex] : null;
    public string FlashProgressText => FlashDeck.Count == 0 ? "0 / 0" : $"{_flashIndex + 1} / {FlashDeck.Count}";
    public bool FlashFlipped { get => _flashFlipped; set => SetProperty(ref _flashFlipped, value); }

    // Export
    public string ExportScope { get => _exportScope; set { if (SetProperty(ref _exportScope, value)) OnPropertyChanged(nameof(ExportPreviewCount)); } }
    public int ExportPreviewCount => GetExportQuestions().Count;
    public int ImportedCount => _userState.CustomImportedQuestions.Count;
    public string StateFilePath => DataService.StateFileLocation;

    // Toast & Modal
    public string ToastMessage { get => _toastMessage; private set => SetProperty(ref _toastMessage, value); }
    public bool IsToastVisible { get => _isToastVisible; private set => SetProperty(ref _isToastVisible, value); }
    public bool IsModalOpen { get => _isModalOpen; private set => SetProperty(ref _isModalOpen, value); }
    public string ModalTitle { get => _modalTitle; private set => SetProperty(ref _modalTitle, value); }
    public string ModalMessage { get => _modalMessage; private set => SetProperty(ref _modalMessage, value); }
    public string ModalConfirmText { get => _modalConfirmText; private set => SetProperty(ref _modalConfirmText, value); }
    public bool ModalIsDanger { get => _modalIsDanger; private set => SetProperty(ref _modalIsDanger, value); }

    // Commands
    public RelayCommand SwitchExamCommand { get; }
    public RelayCommand ToggleThemeCommand { get; }
    public RelayCommand SetThemeCommand { get; }
    public RelayCommand QuickLaunchExamCommand { get; }
    public RelayCommand OpenStudyModeCommand { get; }
    public RelayCommand ToggleStudyOptionCommand { get; }
    public RelayCommand CheckStudyAnswerCommand { get; }
    public RelayCommand NextStudyCommand { get; }
    public RelayCommand PrevStudyCommand { get; }
    public RelayCommand ToggleStudyBookmarkCommand { get; }
    public RelayCommand ToggleBrowserBookmarkCommand { get; }
    public RelayCommand ClearBrowserFiltersCommand { get; }
    public RelayCommand StudySelectedBrowserCommand { get; }
    public RelayCommand FlipFlashcardCommand { get; }
    public RelayCommand NextFlashCommand { get; }
    public RelayCommand PrevFlashCommand { get; }
    public RelayCommand ShuffleFlashCommand { get; }
    public RelayCommand MarkFlashKnownCommand { get; }
    public RelayCommand MarkFlashReviewCommand { get; }
    public RelayCommand ExportCommand { get; }
    public RelayCommand ImportJsonCommand { get; }
    public RelayCommand ResetProgressCommand { get; }
    public RelayCommand ModalConfirmCommand { get; }
    public RelayCommand ModalCancelCommand { get; }
    public RelayCommand DismissToastCommand { get; }

    public MainViewModel()
    {
        _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
        _toastTimer.Tick += (_, _) => { _toastTimer.Stop(); IsToastVisible = false; };

        Blueprints = _dataService.LoadBlueprints();
        _userState = _dataService.LoadUserState();
        AllQuestions.AddRange(_dataService.LoadBuiltInQuestions());
        AllQuestions.AddRange(_userState.CustomImportedQuestions);

        _activeTheme = string.Equals(_userState.Theme, ThemeService.Azure, StringComparison.OrdinalIgnoreCase)
            ? ThemeService.Azure : ThemeService.Lavender;
        ThemeService.ApplyTheme(_activeTheme);

        _activeExamCode = Blueprints.Any(b => b.ExamCode == _userState.ActiveExamCode)
            ? _userState.ActiveExamCode
            : (Blueprints.FirstOrDefault()?.ExamCode ?? "CCAO-F");

        Simulator = new ExamSimulatorViewModel(this);
        Simulator.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ExamSimulatorViewModel.IsFullScreenExamChrome))
                OnPropertyChanged(nameof(IsShellVisible));
        };

        SwitchExamCommand = new RelayCommand(p => { if (p is string code) ActiveExamCode = code; });
        ToggleThemeCommand = new RelayCommand(() => ActiveTheme = IsLavenderTheme ? ThemeService.Azure : ThemeService.Lavender);
        SetThemeCommand = new RelayCommand(p => { if (p is string t) ActiveTheme = t; });
        QuickLaunchExamCommand = new RelayCommand(p =>
        {
            CurrentPage = AppPage.Simulator;
            Simulator.LaunchQuickPreset(p as string ?? "Full");
        });
        OpenStudyModeCommand = new RelayCommand(p =>
        {
            if (p is string mode) StudyFilterMode = mode;
            CurrentPage = AppPage.Study;
        });
        ToggleStudyOptionCommand = new RelayCommand(p => { if (p is StudyOptionVm opt && !StudyAnswerRevealed) SelectStudyOption(opt); });
        CheckStudyAnswerCommand = new RelayCommand(CheckStudyAnswer);
        NextStudyCommand = new RelayCommand(() => { if (_studyIndex < StudyDeck.Count - 1) LoadStudyIndex(_studyIndex + 1); });
        PrevStudyCommand = new RelayCommand(() => { if (_studyIndex > 0) LoadStudyIndex(_studyIndex - 1); });
        ToggleStudyBookmarkCommand = new RelayCommand(() =>
        {
            if (CurrentStudyQuestion == null) return;
            ToggleBookmark(CurrentStudyQuestion.Id);
            OnPropertyChanged(nameof(IsStudyBookmarked));
        });
        ToggleBrowserBookmarkCommand = new RelayCommand(() =>
        {
            if (SelectedBrowserQuestion == null) return;
            ToggleBookmark(SelectedBrowserQuestion.Id);
            OnPropertyChanged(nameof(IsSelectedBrowserBookmarked));
        });
        ClearBrowserFiltersCommand = new RelayCommand(() =>
        {
            SearchQuery = "";
            BrowserDomainFilter = "All";
            BrowserDifficultyFilter = "All";
            BrowserStatusFilter = "All";
        });
        StudySelectedBrowserCommand = new RelayCommand(() =>
        {
            if (SelectedBrowserQuestion == null) return;
            StudyFilterMode = "All";
            StudyDomainFilter = "All";
            var idx = StudyDeck.IndexOf(SelectedBrowserQuestion);
            if (idx >= 0) LoadStudyIndex(idx);
            CurrentPage = AppPage.Study;
        });
        FlipFlashcardCommand = new RelayCommand(() => FlashFlipped = !FlashFlipped);
        NextFlashCommand = new RelayCommand(() => { if (FlashDeck.Count > 0) { _flashIndex = (_flashIndex + 1) % FlashDeck.Count; FlashFlipped = false; OnPropertyChanged(nameof(CurrentFlashcard)); OnPropertyChanged(nameof(FlashProgressText)); } });
        PrevFlashCommand = new RelayCommand(() => { if (FlashDeck.Count > 0) { _flashIndex = (_flashIndex - 1 + FlashDeck.Count) % FlashDeck.Count; FlashFlipped = false; OnPropertyChanged(nameof(CurrentFlashcard)); OnPropertyChanged(nameof(FlashProgressText)); } });
        ShuffleFlashCommand = new RelayCommand(ShuffleFlashcards);
        MarkFlashKnownCommand = new RelayCommand(() =>
        {
            if (CurrentFlashcard == null) return;
            RecordQuestionOutcome(CurrentFlashcard.Id, true);
            ShowToast("Marked mastered — nice work!");
            NextFlashCommand.Execute(null);
        });
        MarkFlashReviewCommand = new RelayCommand(() =>
        {
            if (CurrentFlashcard == null) return;
            RecordQuestionOutcome(CurrentFlashcard.Id, false);
            ShowToast("Added to weak-area review queue.");
            NextFlashCommand.Execute(null);
        });
        ExportCommand = new RelayCommand(p => RunExport(p as string ?? "json"));
        ImportJsonCommand = new RelayCommand(RunImportJson);
        ResetProgressCommand = new RelayCommand(() =>
        {
            ShowConfirm("Reset Study Progress?", "This clears all attempt history, bookmarks, notes, and weak-area markers. Built-in and imported question banks stay intact.", "Reset All", () =>
            {
                _userState.ProgressByQuestionId.Clear();
                _userState.ExamHistory.Clear();
                _dataService.SaveUserState(_userState);
                RefreshAnalytics();
                RefreshBrowser();
                BuildStudyDeck();
                ShowToast("Study progress reset.");
            }, isDanger: true);
        });
        ModalConfirmCommand = new RelayCommand(() =>
        {
            var act = _modalConfirmAction;
            IsModalOpen = false;
            _modalConfirmAction = null;
            act?.Invoke();
        });
        ModalCancelCommand = new RelayCommand(() => { IsModalOpen = false; _modalConfirmAction = null; });
        DismissToastCommand = new RelayCommand(() => { _toastTimer.Stop(); IsToastVisible = false; });

        RefreshDomainFilters();
        RefreshBrowser();
        BuildStudyDeck();
        BuildFlashDeck();
        RefreshAnalytics();
        Simulator.RefreshSetupDomains(ActiveBlueprint);
    }

    public bool IsBookmarked(string questionId) => _userState.ProgressByQuestionId.TryGetValue(questionId, out var p) && p.IsBookmarked;

    private QuestionProgress GetOrCreateProgress(string id)
    {
        if (!_userState.ProgressByQuestionId.TryGetValue(id, out var p))
        {
            p = new QuestionProgress();
            _userState.ProgressByQuestionId[id] = p;
        }
        return p;
    }

    public void ToggleBookmark(string questionId)
    {
        var p = GetOrCreateProgress(questionId);
        p.IsBookmarked = !p.IsBookmarked;
        _dataService.SaveUserState(_userState);
        OnPropertyChanged(nameof(BookmarkedCount));
        OnPropertyChanged(nameof(ExportPreviewCount));
        ShowToast(p.IsBookmarked ? "Bookmarked question." : "Removed bookmark.");
    }

    public void RecordQuestionOutcome(string questionId, bool isCorrect)
    {
        var p = GetOrCreateProgress(questionId);
        p.Attempts++;
        if (isCorrect) p.CorrectCount++;
        p.LastWasCorrect = isCorrect;
        p.LastAttemptUtc = DateTime.UtcNow;
        p.NeedsReview = !isCorrect;
        _dataService.SaveUserState(_userState);
        OnPropertyChanged(nameof(AnsweredUniqueCount));
        OnPropertyChanged(nameof(AccuracyPercent));
        OnPropertyChanged(nameof(WeakCount));
        OnPropertyChanged(nameof(EstimatedReadinessScore));
        OnPropertyChanged(nameof(ReadinessBadge));
    }

    public void SaveExamRecord(ExamAttemptRecord record)
    {
        _userState.ExamHistory.Insert(0, record);
        _dataService.SaveUserState(_userState);
        RefreshAnalytics();
    }

    public void ShowToast(string message)
    {
        ToastMessage = message;
        IsToastVisible = true;
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    public void ShowConfirm(string title, string message, string confirmText, Action onConfirm, bool isDanger = false)
    {
        ModalTitle = title;
        ModalMessage = message;
        ModalConfirmText = confirmText;
        ModalIsDanger = isDanger;
        _modalConfirmAction = onConfirm;
        IsModalOpen = true;
    }

    private void RefreshDomainFilters()
    {
        DomainFilterChoices.Clear();
        DomainFilterChoices.Add("All");
        if (ActiveBlueprint != null)
        {
            foreach (var d in ActiveBlueprint.Domains)
                DomainFilterChoices.Add(d.Id);
        }
        _browserDomainFilter = "All";
        _studyDomainFilter = "All";
        OnPropertyChanged(nameof(BrowserDomainFilter));
        OnPropertyChanged(nameof(StudyDomainFilter));
    }

    private void RefreshBrowser()
    {
        IEnumerable<Question> q = ActiveExamQuestions;
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var term = SearchQuery.Trim();
            q = q.Where(x =>
                x.Id.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ScenarioTitle.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ScenarioContext.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Stem.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Tags.Any(t => t.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }
        if (BrowserDomainFilter != "All") q = q.Where(x => x.DomainId == BrowserDomainFilter);
        if (BrowserDifficultyFilter != "All") q = q.Where(x => string.Equals(x.Difficulty, BrowserDifficultyFilter, StringComparison.OrdinalIgnoreCase));
        if (BrowserStatusFilter == "Bookmarked") q = q.Where(x => IsBookmarked(x.Id));
        else if (BrowserStatusFilter == "Weak") q = q.Where(x => _userState.ProgressByQuestionId.TryGetValue(x.Id, out var p) && p.NeedsReview);
        else if (BrowserStatusFilter == "Multi-Select") q = q.Where(x => x.IsMultiSelect);

        var prevId = SelectedBrowserQuestion?.Id;
        FilteredBrowserQuestions.Clear();
        foreach (var item in q) FilteredBrowserQuestions.Add(item);
        SelectedBrowserQuestion = FilteredBrowserQuestions.FirstOrDefault(x => x.Id == prevId) ?? FilteredBrowserQuestions.FirstOrDefault();
    }

    private void BuildStudyDeck()
    {
        IEnumerable<Question> q = ActiveExamQuestions;
        if (StudyFilterMode == "Bookmarked") q = q.Where(x => IsBookmarked(x.Id));
        else if (StudyFilterMode == "Weak") q = q.Where(x => _userState.ProgressByQuestionId.TryGetValue(x.Id, out var p) && p.NeedsReview);
        if (StudyDomainFilter != "All") q = q.Where(x => x.DomainId == StudyDomainFilter);

        StudyDeck.Clear();
        foreach (var item in q) StudyDeck.Add(item);
        if (StudyDeck.Count > 0) LoadStudyIndex(0);
        else
        {
            _studyIndex = -1;
            StudyOptions.Clear();
            StudyAnswerRevealed = false;
            OnPropertyChanged(nameof(CurrentStudyQuestion));
            OnPropertyChanged(nameof(StudyProgressText));
            OnPropertyChanged(nameof(IsStudyBookmarked));
        }
    }

    private void LoadStudyIndex(int index)
    {
        _studyIndex = index;
        StudyAnswerRevealed = false;
        StudyLastCorrect = false;
        StudyOptions.Clear();
        var q = CurrentStudyQuestion;
        if (q != null)
        {
            foreach (var o in q.Options)
            {
                StudyOptions.Add(new StudyOptionVm
                {
                    Id = o.Id,
                    Text = o.Text,
                    Explanation = q.OptionExplanations.TryGetValue(o.Id, out var exp) ? exp : ""
                });
            }
            _studyPersonalNote = _userState.ProgressByQuestionId.TryGetValue(q.Id, out var p) ? p.PersonalNote : "";
        }
        else _studyPersonalNote = "";

        OnPropertyChanged(nameof(CurrentStudyQuestion));
        OnPropertyChanged(nameof(StudyProgressText));
        OnPropertyChanged(nameof(IsStudyBookmarked));
        OnPropertyChanged(nameof(StudyPersonalNote));
    }

    private void SelectStudyOption(StudyOptionVm opt)
    {
        var q = CurrentStudyQuestion;
        if (q == null) return;
        if (q.IsMultiSelect)
        {
            if (opt.IsSelected) opt.IsSelected = false;
            else if (StudyOptions.Count(o => o.IsSelected) < q.SelectCount) opt.IsSelected = true;
            else ShowToast($"This question expects {q.SelectCount} choices.");
        }
        else
        {
            foreach (var other in StudyOptions) other.IsSelected = ReferenceEquals(other, opt);
        }
    }

    private void CheckStudyAnswer()
    {
        var q = CurrentStudyQuestion;
        if (q == null) return;
        var picked = StudyOptions.Where(o => o.IsSelected).Select(o => o.Id).ToList();
        if (picked.Count == 0) { ShowToast("Choose an answer option first."); return; }

        bool ok = q.IsCorrectSelection(picked);
        foreach (var opt in StudyOptions)
        {
            opt.IsCorrectChoice = q.CorrectOptionIds.Contains(opt.Id, StringComparer.OrdinalIgnoreCase);
            opt.IsChecked = true;
        }
        StudyLastCorrect = ok;
        StudyAnswerRevealed = true;
        RecordQuestionOutcome(q.Id, ok);
        RefreshAnalytics();
    }

    private void BuildFlashDeck()
    {
        FlashDeck.Clear();
        foreach (var q in ActiveExamQuestions) FlashDeck.Add(q);
        _flashIndex = 0;
        FlashFlipped = false;
        OnPropertyChanged(nameof(CurrentFlashcard));
        OnPropertyChanged(nameof(FlashProgressText));
    }

    private void ShuffleFlashcards()
    {
        var rng = new Random();
        var items = FlashDeck.OrderBy(_ => rng.Next()).ToList();
        FlashDeck.Clear();
        foreach (var q in items) FlashDeck.Add(q);
        _flashIndex = 0;
        FlashFlipped = false;
        OnPropertyChanged(nameof(CurrentFlashcard));
        OnPropertyChanged(nameof(FlashProgressText));
        ShowToast("Flashcards shuffled.");
    }

    public void RefreshAnalytics()
    {
        DashboardDomainSummaries.Clear();
        if (ActiveBlueprint != null)
        {
            foreach (var d in ActiveBlueprint.Domains)
            {
                var domQs = ActiveExamQuestions.Where(q => q.DomainId == d.Id).ToList();
                int attempts = 0, correct = 0;
                foreach (var q in domQs)
                {
                    if (_userState.ProgressByQuestionId.TryGetValue(q.Id, out var p))
                    {
                        attempts += p.Attempts;
                        correct += p.CorrectCount;
                    }
                }
                DashboardDomainSummaries.Add(new DomainScoreSummary
                {
                    DomainId = d.Id,
                    DomainName = d.Name,
                    WeightPercent = d.WeightPercent,
                    Correct = correct,
                    Total = attempts
                });
            }
        }

        RecentHistory.Clear();
        foreach (var h in _userState.ExamHistory.Take(30)) RecentHistory.Add(h);

        OnPropertyChanged(nameof(AnsweredUniqueCount));
        OnPropertyChanged(nameof(BookmarkedCount));
        OnPropertyChanged(nameof(WeakCount));
        OnPropertyChanged(nameof(AccuracyPercent));
        OnPropertyChanged(nameof(EstimatedReadinessScore));
        OnPropertyChanged(nameof(ReadinessBadge));
        OnPropertyChanged(nameof(ExportPreviewCount));
    }

    private List<Question> GetExportQuestions() => ExportScope switch
    {
        "AllExams" => AllQuestions.ToList(),
        "Bookmarked" => AllQuestions.Where(q => IsBookmarked(q.Id)).ToList(),
        "Weak" => AllQuestions.Where(q => _userState.ProgressByQuestionId.TryGetValue(q.Id, out var p) && p.NeedsReview).ToList(),
        _ => ActiveExamQuestions.ToList()
    };

    private void RunExport(string format)
    {
        var items = GetExportQuestions();
        if (items.Count == 0) { ShowToast("No questions match the selected export scope."); return; }

        var (ext, filter) = format switch
        {
            "csv" => ("csv", "CSV File (*.csv)|*.csv"),
            "md" => ("md", "Markdown Study Guide (*.md)|*.md"),
            "html" => ("html", "Printable HTML Sheet (*.html)|*.html"),
            "anki" => ("tsv", "Anki TSV Deck (*.tsv)|*.tsv"),
            _ => ("json", "JSON Question Bank (*.json)|*.json")
        };

        var dlg = new SaveFileDialog
        {
            Filter = filter,
            DefaultExt = ext,
            FileName = $"ClaudeCertStudio-{ExportScope}-{DateTime.Now:yyyyMMdd}.{ext}"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            string title = $"Claude Cert Studio — {ExportScope} Study Pack";
            switch (format)
            {
                case "csv": ExportService.ExportCsv(dlg.FileName, items); break;
                case "md": ExportService.ExportMarkdown(dlg.FileName, items, title); break;
                case "html": ExportService.ExportHtml(dlg.FileName, items, title); break;
                case "anki": ExportService.ExportAnkiTsv(dlg.FileName, items); break;
                default: ExportService.ExportJson(dlg.FileName, items); break;
            }
            ShowToast($"Exported {items.Count} questions to {Path.GetFileName(dlg.FileName)}");
        }
        catch (Exception ex)
        {
            ShowToast($"Export failed: {ex.Message}");
        }
    }

    private void RunImportJson()
    {
        var dlg = new OpenFileDialog { Filter = "JSON Question Pack (*.json)|*.json" };
        if (dlg.ShowDialog() != true) return;

        var (questions, errors) = _dataService.ParseImportedQuestionFile(dlg.FileName);
        int added = 0;
        foreach (var q in questions)
        {
            if (AllQuestions.Any(x => string.Equals(x.Id, q.Id, StringComparison.OrdinalIgnoreCase))) continue;
            AllQuestions.Add(q);
            _userState.CustomImportedQuestions.Add(q);
            added++;
        }
        if (added > 0)
        {
            _dataService.SaveUserState(_userState);
            OnPropertyChanged(nameof(ActiveExamQuestionCount));
            OnPropertyChanged(nameof(TotalBankCount));
            OnPropertyChanged(nameof(ImportedCount));
            RefreshBrowser();
            BuildStudyDeck();
            BuildFlashDeck();
            RefreshAnalytics();
        }

        if (added > 0) ShowToast($"Imported {added} new question(s).{(errors.Count > 0 ? $" ({errors.Count} skipped)" : "")}");
        else ShowToast(errors.Count > 0 ? errors[0] : "All questions in that file were already imported.");
    }
}
