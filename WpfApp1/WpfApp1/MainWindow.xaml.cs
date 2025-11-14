using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace KuferBabci
{
    public partial class MainWindow : Window
    {
        private List<string> _allWords = new();
        private List<string> _sequence = new();     
        private int _score = 0;
        private int _drawIndex = 0;                 
        private bool _gameOver = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadWords();
            ResetGame();
        }

        private void LoadWords()
        {
            
                _allWords = new List<string>
                {
                    "kubek", "szalik", "obrus", "kolczyki", "lusterko",
                    "koc", "aparat", "zdjęcie", "pudełko", "zegarek",
                    "medal", "pióro", "notatnik"
                };
         
        }

        private void ResetGame()
        {
            _score = 0;
            _sequence.Clear();
            _drawIndex = 0;
            _gameOver = false;

            var rng = new Random();
            for (int i = _allWords.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (_allWords[i], _allWords[j]) = (_allWords[j], _allWords[i]);
            }

            UpdateUiAfterReset();
        }

        private void UpdateUiAfterReset()
        {
            NewWordText.Text = "—";
            SequenceInput.Text = "";
            ScoreText.Text = _score.ToString();
            RemainingText.Text = (_allWords.Count - _drawIndex).ToString();
            StatusText.Text = "Kliknij „Losuj słowo”, aby rozpocząć.";
            SetButtonsEnabled(draw: true, check: true, restart: true);
        }

        private void SetButtonsEnabled(bool draw, bool check, bool restart)
        {
            DrawButton.IsEnabled = draw && !_gameOver;
            CheckButton.IsEnabled = check && !_gameOver;
            RestartButton.IsEnabled = restart;
        }

        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            if (_gameOver)
                return;

            if (_drawIndex >= _allWords.Count)
            {
                StatusText.Text = "Koniec gry – wykorzystano wszystkie słowa. Świetna pamięć!";
                _gameOver = true;
                SetButtonsEnabled(draw: false, check: false, restart: true);
                return;
            }

            string newWord = _allWords[_drawIndex];
            _drawIndex++;

        
            _sequence.Add(newWord);
            NewWordText.Text = newWord;
            RemainingText.Text = (_allWords.Count - _drawIndex).ToString();

            StatusText.Text = "Wpisz całą sekwencję od początku (słowa oddziel spacją), potem kliknij „Sprawdź”.";
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (_gameOver)
                return;

            string userInputRaw = (SequenceInput.Text ?? string.Empty).Trim();

          
            var userTokens = userInputRaw
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .ToList();

            var correctTokens = _sequence;

            bool isCorrect = userTokens.Count == correctTokens.Count &&
                             userTokens.Zip(correctTokens, (u, c) => string.Equals(u, c, StringComparison.OrdinalIgnoreCase))
                                       .All(eq => eq);

            if (isCorrect)
            {
                _score++;
                ScoreText.Text = _score.ToString();
                StatusText.Text = "Poprawnie! Wylosuj kolejne słowo.";
                SequenceInput.Text = ""; 
                NewWordText.Text = "—";
                SetButtonsEnabled(draw: true, check: true, restart: true);

                
                if (_drawIndex >= _allWords.Count)
                {
                    StatusText.Text = "Brawo! Wszystkie słowa odgadnięte. Koniec gry.";
                    _gameOver = true;
                    SetButtonsEnabled(draw: false, check: false, restart: true);
                }
            }
            else
            {
                StatusText.Text = "Niepoprawna odpowiedź. Koniec gry.";
                _gameOver = true;
                SetButtonsEnabled(draw: false, check: false, restart: true);
            }
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            ResetGame();
        }

      
    }
}
