//Author: Mackinley Price 
//Created: 2026-10-08
//Last Modified: 2026-10-18

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;



namespace TicTacToe
{
    public partial class TicTacToe : Form
    {
        //Fields 
        int xScoreValue = 0;
        int oScoreValue = 0;
        Boolean xPlayerTurn = true;
        Label[] gameGridBoxes;
        Color xColour = Color.FromArgb(91, 23, 231);
        Color oColour = Color.FromArgb(227, 163, 225);

        /// <summary>
        /// Clear the images on the board 
        /// </summary>
        private void ClearGameImages(object sender = null, EventArgs e = null)
        {
            box1.Text = "";
            box2.Text = "";
            box3.Text = "";
            box4.Text = "";
            box5.Text = "";
            box6.Text = "";
            box7.Text = "";
            box8.Text = "";
            box9.Text = "";
        }

        public TicTacToe()
        {
            InitializeComponent();
            //array of labels on the game grid
            gameGridBoxes = new Label[] {
                box1 , box2 , box3 , box4 , box5 , box6 , box7 , box8 , box9
            };
            winIconLabel.Text = null;
            playerTurnLabel.Text = null;

            ClearGameImages();
        }

        //Check board for winning combinations 
        string CheckBoard()
        {
            // 0,1,2
            if (!string.IsNullOrEmpty(gameGridBoxes[0].Text) && gameGridBoxes[0].Text == gameGridBoxes[1].Text && gameGridBoxes[1].Text == gameGridBoxes[2].Text)
            {
                return gameGridBoxes[0].Text;
            }
            // 3,4,5
            else if (!string.IsNullOrEmpty(gameGridBoxes[3].Text) && gameGridBoxes[3].Text == gameGridBoxes[4].Text && gameGridBoxes[4].Text == gameGridBoxes[5].Text)
            {
                return gameGridBoxes[3].Text;
            }
            //6,7,8
            else if (!string.IsNullOrEmpty(gameGridBoxes[6].Text) && gameGridBoxes[6].Text == gameGridBoxes[7].Text && gameGridBoxes[7].Text == gameGridBoxes[8].Text)
            {
                return gameGridBoxes[6].Text;
            }
            //0,3,6
            else if (!string.IsNullOrEmpty(gameGridBoxes[0].Text) && gameGridBoxes[0].Text == gameGridBoxes[3].Text && gameGridBoxes[3].Text == gameGridBoxes[6].Text)
            {
                return gameGridBoxes[0].Text;
            }
            //1,4,7
            else if (!string.IsNullOrEmpty(gameGridBoxes[1].Text) && gameGridBoxes[1].Text == gameGridBoxes[4].Text && gameGridBoxes[4].Text == gameGridBoxes[7].Text)
            {
                return gameGridBoxes[1].Text;
            }
            // 2,5,8
            else if (!string.IsNullOrEmpty(gameGridBoxes[2].Text) && gameGridBoxes[2].Text == gameGridBoxes[5].Text && gameGridBoxes[5].Text == gameGridBoxes[8].Text)
            {
                return gameGridBoxes[2].Text;
            }
            //0,4,8 
            else if (!string.IsNullOrEmpty(gameGridBoxes[0].Text) && gameGridBoxes[0].Text == gameGridBoxes[4].Text && gameGridBoxes[4].Text == gameGridBoxes[8].Text)
            {
                return gameGridBoxes[0].Text;
            }
            //2,4,6
            else if (!string.IsNullOrEmpty(gameGridBoxes[2].Text) && gameGridBoxes[2].Text == gameGridBoxes[4].Text && gameGridBoxes[4].Text == gameGridBoxes[6].Text)
            {
                return gameGridBoxes[2].Text;
            }

            // Check for a tie (if all boxes are full and no one won)
            if (gameGridBoxes.All(box => !string.IsNullOrEmpty(box.Text)))
            {
                return "Tie";
            }

            return null;
        }

        /// <summary>
        /// update the score when a round winner is found 
        /// </summary>
        void UpdateScore(string roundWinner)
        {
            if (roundWinner == null) return;

            // x wins
            if (roundWinner == "X")
            {
                xScoreValue++;
                xScore.Text = $"{xScoreValue}";
            }
            // o wins
            else if (roundWinner == "O")
            {
                oScoreValue++;
                oScore.Text = $"{oScoreValue}";
            }

            // Trigger winner details and match reset prompt
            UpdateWinner(roundWinner);
        }
        /// <summary>
        /// Reset game board and restart game
        /// </summary>
        void Restart()
        {
            ClearGameImages();
            xPlayerTurn = true; // Reset turn back to X player
            playerTurnLabel.Text = $"It's {xPlayerBox.Text}'s turn!";

        }
        /// <summary>
        /// Set the winner label to who ever's score is higher
        /// </summary>
        void UpdateWinnerLabel()
        {
            if (xScoreValue > oScoreValue)
            {
                winIconLabel.ForeColor = xColour;
                winIconLabel.Text = "X";
            }
            else if (xScoreValue < oScoreValue)
            {
                winIconLabel.ForeColor = oColour;
                winIconLabel.Text = "O";
            }
            else 
            {
                winIconLabel.Text = "";
            }
        }

        /// <summary>
        /// Update the round winner 
        /// </summary>
        void UpdateWinner(string roundWinner)
        {
            UpdateWinnerLabel();
            String winnerName = "";
            // if player x wins change the winner name to X
            if (roundWinner == "X")
            {
                winnerName = xPlayerBox.Text;
            }
            // if player o wins change the winner name to O
            else if (roundWinner == "O")
            {
                if (oPlayerBox.Text == "")
                {
                    winnerName = "Computer";
                }
                else 
                { 
                    winnerName = oPlayerBox.Text; 
                }
            }
            // if tie - change the winner name to Tie
            else if (roundWinner == "Tie")
            {
                winnerName = "No one";
            }

            if (winnerName.Length > 0)
            {
                DialogResult result = MessageBox.Show($"{winnerName} wins! \n Do you want to play again?", "Game Over!", MessageBoxButtons.YesNo);
                //close app if player chooses no 
                if (result == DialogResult.No)
                {
                    Close();
                }
                else
                {
                    winnerName = "";
                    Restart();
                }
            }
        }
        /// <summary>
        /// Event to get the players names when they type in the boxes and default to player x's turn 
        /// </summary>
        private void GetPlayerName(object sender = null, EventArgs e = null)
        {
            string xPlayer = xPlayerBox.Text;
            string oPlayer = oPlayerBox.Text;
            if (xPlayer.Length > 0 && oPlayer.Length > 0 || xPlayer.Length > 0 && singlePlayerBtn.Checked)
            {
                playerTurnLabel.Text = $"It's {xPlayer}'s turn!";
            }
        }

        // Event to trigger when Single Player checkbox is checked
        private void SinglePlayerBtn_CheckedChanged(object sender, EventArgs e)
        {
            //grey out box if its the computers player 
            if (singlePlayerBtn.Checked)
            {
                oPlayerBox.Text = "Computer";
                oPlayerBox.ReadOnly = true;
            }
            //if deselected reset the box values 
            else
            {
                oPlayerBox.Text = "";
                oPlayerBox.ReadOnly = false;
            }
        }
        /// <summary>
        /// method for the computer to take their turn and choose a box to be o 
        /// </summary>
        private void ComputerTurn()
        {          
            //List for empty labels 
            List<Label> emptyBoxes = new List<Label>();
            //random variable
            Random random = new Random();
            //go through all the boxes and add the empty ones to a list 
            foreach (Label box in gameGridBoxes)
            {
                if (box.Text == "")
                {
                    emptyBoxes.Add(box);
                }
            }
            if (emptyBoxes.Count == 0)
            {
                return;
            }

            // Pick a random position from empty list
            int randomPosition = random.Next(0, emptyBoxes.Count);

            // Grab that specific label from list
            Label chosenBox = emptyBoxes[randomPosition];

            // set that box for computer's move 
            chosenBox.ForeColor = oColour;
            chosenBox.Text = "O";

            // Switch the turn back to Player X
            xPlayerTurn = true;
            playerTurnLabel.Text = $"It's {xPlayerBox.Text}'s turn!";

            // check board after the computer's move
            string roundWinner = CheckBoard();
            UpdateScore(roundWinner);
        }

        /// <summary>
        /// Handles grid click actions
        /// </summary>
        public void ClickedAnyGrid(object sender, MouseEventArgs e)
        {
            string xPlayer = xPlayerBox.Text;
            string oPlayer = oPlayerBox.Text;
            //convert the sender control into a label 
            Label clickedBox = (Label)sender;

            //dont start until required player names are entered
            if (xPlayer.Length > 0 && oPlayer.Length > 0 || xPlayer.Length > 0 && singlePlayerBtn.Checked)
            {
                xPlayerBox.ReadOnly = true;
                oPlayerBox.ReadOnly = true;

                // Changes the label to X or O depending on whose turn it is
                if (clickedBox.Text == string.Empty)
                {
                    // If player x's turn set clicked box text to x and end turn 
                    if (xPlayerTurn)
                    {
                        singlePlayerBtn.Enabled = false;
                        clickedBox.ForeColor = xColour;
                        clickedBox.Text = "X";
                        xPlayerTurn = false;
                        //check board and update score and winner 
                        string roundWinner = CheckBoard();
                        UpdateScore(roundWinner);

                        // If single player turn get computer to take turn 
                        if (singlePlayerBtn.Checked && roundWinner == null)
                        {
                            playerTurnLabel.Text = $"It's Computer's turn!";
                            //make the game pause so it takes a second before the computer executes its turn 
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(1000);
                            ComputerTurn();
                        }
                        // If not player x's turn and not single player change label to o players turn 
                        else if (!singlePlayerBtn.Checked && roundWinner == null)
                        {
                            playerTurnLabel.Text = $"It's {oPlayer}'s turn!";
                        }
                    }// if not single player and not player x turn set clicked box text to o and end turn 
                    else if (!singlePlayerBtn.Checked) 
                    {
                        clickedBox.ForeColor = oColour;
                        clickedBox.Text = "O";
                        xPlayerTurn = true;
                        playerTurnLabel.Text = $"It's {xPlayer}'s turn!";
                        //check board and update score and winner
                        string roundWinner = CheckBoard();
                        UpdateScore(roundWinner);
                    }
                }
                //if box is not empty show error
             else
                {
                    errorToolTip.Show("Select available box", clickedBox, 4000);
                }
            }
            //show error if player x's name is empty
            else if (xPlayer.Length == 0)
            {
                errorToolTip.Show("Please enter name", xPlayerBox, 4000);
            }
            //show error is player o's name is empty if single player isnt checked 
            else if (oPlayer.Length == 0 && !singlePlayerBtn.Checked)
            {
                errorToolTip.Show("Please enter name or select single player", oPlayerBox, 4000);
            }
        }
        /// <summary>
        /// Assign the colours selected to the labels and button for both players 
        /// </summary>
        private void AssignColour(object sender, EventArgs e)
        {
            //convert the sender control into a label
            Button clickedButton = (Button)sender;
            if (clickedButton.Name == xColourBtn.Name && colorDialog1.ShowDialog() == DialogResult.OK)
            {
                xColour = colorDialog1.Color;
                xColourBtn.BackColor = xColour;
                xLabel.ForeColor = xColour;
            }
            else if (clickedButton.Name == oColourBtn.Name && colorDialog1.ShowDialog() == DialogResult.OK)
            {
                oColour = colorDialog1.Color;
                oColourBtn.BackColor = oColour;
                oLabel.ForeColor = oColour;
            }
        }
    }
}