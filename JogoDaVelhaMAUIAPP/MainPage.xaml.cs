using System.Reflection.Metadata.Ecma335;

namespace JogoDaVelhaMAUIAPP
{
    public partial class MainPage : ContentPage
    {
        private  Player currentPlayer = Player.X;
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.Text = currentPlayer.ToString();
            btn.IsEnabled = false;

            if(CheckTheWinner(out var w))
            {
                await PopUp("Prabéns!", $"{w} ganhou");
                return;
            }
            else if (IsDraw())
            {
                await PopUp("Deu Velha", "Bora jogar mais!");
                return;
            }
            currentPlayer = currentPlayer == Player.X ? Player.O : Player.X;
        }

        private string[] Samples()
        {
            return new[]
            {
                btn10.Text, btn11.Text, btn12.Text,
                btn20.Text, btn21.Text, btn22.Text,
                btn30.Text, btn31.Text, btn32.Text
            };
        }

        enum Player {X, O}

        private bool CheckTheWinner(out Player w)
        {
            var samples = Samples();
            foreach (var player in Enum.GetValues<Player>())
            {
                if (WinCombo.Any(c => c.All(i => samples[i] == player.ToString())))
                {
                    w = player;
                    return true;
                }
            }
            w = default;
            return false;
        }

        private bool IsDraw()
        {
            var samples = Samples();
            return samples.All(s => !string.IsNullOrEmpty(s) && !CheckTheWinner(out _));
        }

        private readonly IReadOnlyList<IReadOnlyList<int>> WinCombo = new[]
        {
            new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8}, 
            new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8}, 
            new[]{0,4,8}, new[]{2,4,6} 
        };

        private void Restart()
        {
            Button[] board =
            [
                btn10, btn11, btn12,
                btn20, btn21, btn22,
                btn30, btn31, btn32
            ];

            foreach(var clear in board)
            {
                clear.Text = string.Empty;
                clear.IsEnabled = true;
            }

            currentPlayer = Player.X;
        } 

        private async Task PopUp(string title, string message)
        {
            await DisplayAlertAsync(title, message, "Ok");
            await Task.Delay(2000);
            Restart();
        }
    }

}

