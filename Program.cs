using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniGuessingGame_KatelynNicholson
{

    //Higher/Lower guessing game
    //Program comes up with a random number
    //Player guesses the number.
    //if the random number is Higher. print Higher. If the randim number is Lower. print Lower.
    //if the player gets it correct. player Wins!

    internal class Program
    {
        static void Main()
        {
           //code
            Random random = new Random();
            int randomNumber = random.Next(100);

            //console.writeline "im guessing a number between 1 and 100, can you guess what it is?
            // game generates number
            // prompt opens up for players input
            // mini loader to execute the loop of is it correct? no? is it lower? is it higher?
            //game spits out (correct, lower or higher)
            //if not correct keep allowing guesses 
            //max guesses
            // game end Winner or game end Try again
        }

        static void randomNumberGen()
        {
            //execute random number generator
        }

        static void playerInput()
        {
            //an area for the player to input their guess
        }

        static void isCorrect()
        {
            //check to see if the value input is true
        }

        static void isLower()
        {
            //is the player input lower then the randomNumber generated?
        }

        static void isHigher()
        {
            //is the player input higher then the randomNumber generated?
        }

    }
}
