using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using GuessThePrice.Model;

namespace GuessThePrice.ViewModel
{
    public class GuessThePriceViewModel : ViewModelBase
    {
        GuessThePriceModel model;
        private int minPrice;
        private int maxPrice;
        private string actualPrice;
        private int opPriceGuess;
        private int playerPriceGuess;
        private string winnerText;
        private bool isNextRoundEnabled;
        public int MinPrice { get => minPrice; set { if (minPrice != value) { minPrice = value; OnPropertyChanged(); } } }
        public int MaxPrice { get => maxPrice; set { if (maxPrice != value) { maxPrice = value; OnPropertyChanged(); } } }
        public string ActualPrice { get => actualPrice; set { if (actualPrice != value) { actualPrice = value; OnPropertyChanged(); } } }
        public int OpPriceGuess { get => opPriceGuess; set { if (opPriceGuess != value) { opPriceGuess = value; OnPropertyChanged(); } } }
        public int PlayerPriceGuess { get => playerPriceGuess; set { if (playerPriceGuess != value) { playerPriceGuess = value; OnPropertyChanged(); } } }
        public string WinnerText { get => winnerText; set { if (winnerText != value) { winnerText = value; OnPropertyChanged(); } } }
        public bool IsNextRoundEnabled { get => isNextRoundEnabled; set { if (isNextRoundEnabled != value) { isNextRoundEnabled = value; OnPropertyChanged(); } } }

        public RelayCommand NextRoundCommand { get; private set; }
        public RelayCommand PlayerGuessCommand { get; private set; }
        public GuessThePriceViewModel(GuessThePriceModel model)
        {
            this.model = model;
            NextRoundCommand = new RelayCommand(model.NextRound);
            PlayerGuessCommand = new RelayCommand(() => model.AfterPlayerGuess(playerPriceGuess));
            PlayerPriceGuess = 0;
            model.SetUpNextRound += Model_SetUpNextRound;
            model.AfterGuess += Model_AfterGuess;
            model.GameEnd += Model_GameEnd;
            model.NextRound();
        }

        private void Model_SetUpNextRound(object? sender, GuessThePriceEventArgs e)
        {
            MinPrice = e.MinPrice;
            MaxPrice = e.MaxPrice;
            ActualPrice = e.ActualPrice;
            OpPriceGuess = e.OpPriceGuess;
            WinnerText = e.WinnerText;
            IsNextRoundEnabled = false;
        }
        private void Model_AfterGuess(object? sender, GuessThePriceEventArgs e)
        {
            ActualPrice = e.ActualPrice;
            WinnerText = e.WinnerText;
            IsNextRoundEnabled = true;
        }
        private void Model_GameEnd(object? sender, EventArgs e)
        {
            if (model.PlayerPoints > model.OpponentPoints) MessageBox.Show("After 10 rounds, you have won with " + model.PlayerPoints + " points!", "Game result");
            else if (model.PlayerPoints < model.OpponentPoints) MessageBox.Show("After 10 rounds, your opponent has won with " + model.OpponentPoints + " points!", "Game result");
            else MessageBox.Show("After 10 rounds, both players have" + model.PlayerPoints + " points, so it is a draw!", "Game result");
        }
    }
}
