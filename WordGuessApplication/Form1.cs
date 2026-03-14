using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordGuessApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

          // Word list based on your examples (coordinator, computer, etc.)
        private string[] words = { "computer", "coordinator", "software", "database" };
        private string targetWord;
        private Random rand = new Random();

        private void button1_Click(object sender, EventArgs e)
        {
            string correctWord = "computer";
            string playerGuess = txtGuess.Text.ToLower();

            if (playerGuess == correctWord)
            {
                lblShowWord.Text = correctWord; // Reveal the word
                MessageBox.Show("Correct guess!");
            }
            else
            {
                // Add the wrong word to your ListBox on the right
                lstWrongGuesses.Items.Add(playerGuess);
                MessageBox.Show("Wrong guess! Try again.");
            }

            txtGuess.Clear(); // Empty the box for the next try
        }

    }
    }

