using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HighCardDuelStarter.Repositories;
using HighCardDuelStarter.Services;
using System.Collections.ObjectModel;

namespace HighCardDuelStarter.ViewModels;

public partial class MainViewModel : ObservableObject
    {
        private readonly ICardDealer _dealer;
        private readonly IGameSessionRepository _repository;

        [ObservableProperty]
        private string _player1Name = " ";

        [ObservableProperty]
        private string _player2Name = " ";

        [ObservableProperty]
        private int _player1Score;

        [ObservableProperty]
        private int _player2Score;

        [ObservableProperty]
        private string _lastResultText;

        [ObservableProperty]
        private ObservableCollection<string> _history = new();

    public MainViewModel()
        {
            _dealer = new RandomCardDealer();
            _repository = new InMemoryGameSessionRepository();
        }
    
    [RelayCommand]
    private void DrawTurn()
    {
        var card1 = _dealer.DrawCard();
        var card2 = _dealer.DrawCard();

        string result;
        if (card1.Value > card2.Value)
        {
            Player1Score++;
            result = $"{Player1Name} wins with {card1} vs {card2}";
        }
        else if (card2.Value > card1.Value)
        {
            Player2Score++;
            result = $"{Player2Name} wins with {card2} vs {card1}";
        }
        else
        {
            result = $"Tie! Both drew {card1}";
        }

        LastResultText = result;
        History.Insert(0, result); 
    }
    [RelayCommand]
    private void Reset()
    {
        Player1Score = 0;
        Player2Score = 0;
        LastResultText = "Game Reset";
        History.Clear();
    }

}
