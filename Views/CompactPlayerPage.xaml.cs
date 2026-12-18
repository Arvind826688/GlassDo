using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using GlassDo.ViewModels;
using GlassDo.Models;

namespace GlassDo.Views;

public sealed partial class CompactPlayerPage : Page
{
    public PlayerViewModel ViewModel => App.PlayerViewModel;

    public CompactPlayerPage()
    {
        this.InitializeComponent();
        this.Loaded += Page_Loaded;
        
        ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        ViewModel.RoutineCompleted += ViewModel_RoutineCompleted;
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateStepsList();
        UpdatePlayPauseIcon();
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ViewModel.IsRunning))
        {
            DispatcherQueue.TryEnqueue(() => UpdatePlayPauseIcon());
        }
        else if (e.PropertyName == nameof(ViewModel.CurrentStepIndex))
        {
            DispatcherQueue.TryEnqueue(() => UpdateStepsList());
        }
    }

    private void ViewModel_RoutineCompleted(object? sender, EventArgs e)
    {
        // Navigate back to library when complete
        DispatcherQueue.TryEnqueue(() =>
        {
            if (App.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateCompactTo(typeof(CompactLibraryPage));
            }
        });
    }

    private void UpdateStepsList()
    {
        if (ViewModel.CurrentRoutine == null) return;

        var items = new List<StepDisplayItem>();
        for (int i = 0; i < ViewModel.CurrentRoutine.Steps.Count; i++)
        {
            var step = ViewModel.CurrentRoutine.Steps[i];
            items.Add(new StepDisplayItem
            {
                Title = step.Title,
                Duration = TimeSpan.FromSeconds(step.DurationSeconds).ToString(@"mm\:ss"),
                IsCurrent = i == ViewModel.CurrentStepIndex,
                IsCompleted = i < ViewModel.CurrentStepIndex,
                Index = i + 1
            });
        }

        StepsList.ItemsSource = items;
        StepsList.ItemTemplate = CreateStepTemplate();
    }

    private DataTemplate CreateStepTemplate()
    {
        // Using code to create template since we need dynamic styling
        var template = (DataTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(@"
            <DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                          xmlns:local='using:GlassDo.Views'>
                <Border Padding='8,6' CornerRadius='8' Margin='0,2'>
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width='24'/>
                            <ColumnDefinition Width='*'/>
                            <ColumnDefinition Width='Auto'/>
                        </Grid.ColumnDefinitions>
                        <TextBlock Grid.Column='0' Text='{Binding Index}' FontSize='11' Opacity='0.6' VerticalAlignment='Center'/>
                        <TextBlock Grid.Column='1' Text='{Binding Title}' FontSize='12' TextTrimming='CharacterEllipsis' VerticalAlignment='Center'/>
                        <TextBlock Grid.Column='2' Text='{Binding Duration}' FontSize='11' Opacity='0.6' VerticalAlignment='Center'/>
                    </Grid>
                </Border>
            </DataTemplate>");
        return template;
    }

    private void UpdatePlayPauseIcon()
    {
        PlayPauseIcon.Glyph = ViewModel.IsRunning ? "\uE769" : "\uE768";
    }

    private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.IsRunning)
            ViewModel.PauseCommand.Execute(null);
        else
            ViewModel.StartCommand.Execute(null);
        UpdatePlayPauseIcon();
    }

    private void PreviousButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.PreviousStepCommand.Execute(null);
        UpdateStepsList();
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.NextStepCommand.Execute(null);
        UpdateStepsList();
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.StopCommand.Execute(null);
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateCompactTo(typeof(CompactLibraryPage));
        }
    }
}

public class StepDisplayItem
{
    public int Index { get; set; }
    public string Title { get; set; } = "";
    public string Duration { get; set; } = "";
    public bool IsCurrent { get; set; }
    public bool IsCompleted { get; set; }
}
