using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GuessThePrice.Model
{
    public class GuessThePriceModel
    {
        private int minPrice;
        private int maxPrice;
        private string actualPrice;
        private int opPriceGuess;
        private Random random;
        public event EventHandler<GuessThePriceEventArgs> SetUpNextRound;
        public event EventHandler<GuessThePriceEventArgs> AfterGuess;
        private int playerPoints;
        private int opponentPoints;
        private int round;
        public event EventHandler<EventArgs> GameEnd;
        public int PlayerPoints => playerPoints;
        public int OpponentPoints => opponentPoints;
        public GuessThePriceModel()
        {
            random = new Random();
            playerPoints = 0;
            opponentPoints = 0;
            round = 1;
        }
        public void NextRound()
        {
            minPrice = random.Next(1, 200);
            maxPrice = random.Next(900, 1200);
            actualPrice = random.Next(minPrice, maxPrice).ToString();
            opPriceGuess = random.Next(minPrice, maxPrice);
            round++;
            SetUpNextRound.Invoke(this, new GuessThePriceEventArgs(minPrice, maxPrice, "????", opPriceGuess, ""));
        }
        public void AfterPlayerGuess(int playerGuess)
        {
            int actual = int.Parse(actualPrice);
            string result;
            if (playerGuess < actual && opPriceGuess < actual)
            {
                if (playerGuess > opPriceGuess) { result = "Player Won this round!"; playerPoints++; }
                else { result = "Opponent Won this round!"; opponentPoints++; }
            }
            else if (playerGuess > actual && opPriceGuess > actual) result = "Both players went over!";
            else if (playerGuess < actual) { result = "Player Won this round!"; playerPoints++; }
            else { result = "Opponent Won this round!"; opponentPoints++; }
            AfterGuess.Invoke(this, new GuessThePriceEventArgs(minPrice, maxPrice, actualPrice, opPriceGuess, result));
            if (round == 10) GameEnd.Invoke(this, EventArgs.Empty);
        }
    }
}
