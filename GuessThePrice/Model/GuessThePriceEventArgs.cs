using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessThePrice.Model
{
    public class GuessThePriceEventArgs
    {
        public int MinPrice { get; set; }
        public int MaxPrice { get; set; }
        public string ActualPrice { get; set; }
        public int OpPriceGuess { get; set; }
        public string WinnerText { get; set; }
        public GuessThePriceEventArgs(int minPrice, int maxPrice, string actualPrice, int opPriceGuess, string winnerText)
        {
            MinPrice = minPrice;
            MaxPrice = maxPrice;
            ActualPrice = actualPrice;
            OpPriceGuess = opPriceGuess;
            WinnerText = winnerText;
        }
    }
}
