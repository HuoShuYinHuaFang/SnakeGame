using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Game
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        const int SnakeSquareSize = 20;
        const int SnakeStartCount = 3;
        const int SnakeStartSpeed = 400;
        const int SnakeSpeedThreshold = 100;
        const int snakeSquareSize = 20;
        Brush snakeHead=Brushes.Green;
        Brush snakeBody=Brushes.YellowGreen;
        List<SnakePart> snakeParts = new List<SnakePart>();
        Direction snakeDirection = Direction.Right;
        DispatcherTimer gameTickTimer = new DispatcherTimer();
        private Random rnd = new Random();
        int snakeCount;
        UIElement snakeFood;
        SolidColorBrush foodColor = Brushes.Red;
        int score=0;
        public MainWindow()
        {
            InitializeComponent();
            gameTickTimer.Tick += GameTickTimer_Tick;
        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            DrawGameArea();
            StartGame();
        }

        private void GameTickTimer_Tick(object sender,EventArgs e)
        {
            MoveSnake();
        }

        private void DrawGameArea()
        {
            bool doneDrangwingArea = false;
            int nextX = 0;
            int nextY = 0;
            bool iswhite = false;
            int rowCount = 0;

            while (!doneDrangwingArea)
            {
                Rectangle rect = new Rectangle
                {
                    Width = snakeSquareSize,
                    Height = snakeSquareSize,
                    Fill = iswhite ? Brushes.White : Brushes.Black
                };
                GameArea.Children.Add(rect);
                Canvas.SetTop(rect, nextY);
                Canvas.SetLeft(rect, nextX);
                iswhite = !iswhite;
                nextX += snakeSquareSize;

                if (nextX >= GameArea.ActualWidth)
                {
                    nextX = 0;
                    rowCount++;
                    iswhite = rowCount % 2 == 0 ? false : true;
                    nextY += snakeSquareSize;
                }
                if (nextY >= GameArea.ActualHeight)
                {
                    doneDrangwingArea = true;
                }
            }
        }
        private void DrawSnake()
        {
            foreach(var snakePart in snakeParts)
            {
                if(snakePart.Element==null)
                {
                    snakePart.Element = new Rectangle
                    {
                        Width = snakeSquareSize,
                        Height = snakeSquareSize,
                        Fill = snakePart.IsHead ? snakeHead : snakeBody
                    };
                    GameArea.Children.Add(snakePart.Element);
                    Canvas.SetTop(snakePart.Element, snakePart.Position.Y);
                    Canvas.SetLeft(snakePart.Element, snakePart.Position.X);

                }
            }
        }
        private void MoveSnake()
        {
            while(snakeParts.Count>=snakeCount)
            {
                GameArea.Children.Remove(snakeParts[0].Element);
                snakeParts.RemoveAt(0);
            }
            foreach(var snakePart in snakeParts)
            {
                (snakePart.Element as Rectangle).Fill = snakeBody;
                snakePart.IsHead = false;
            }
            SnakePart snakeHeadPart = snakeParts[snakeParts.Count - 1];
            double nextX = snakeHeadPart.Position.X;
            double nextY = snakeHeadPart.Position.Y;

            switch(snakeDirection)
            {
                case Direction.Right:
                    nextX += snakeSquareSize;
                    break;
                case Direction.Left:
                    nextX -= snakeSquareSize;
                    break;
                case Direction.Up:
                    nextY -= snakeSquareSize;
                    break;
                case Direction.Down:
                    nextY += snakeSquareSize;
                    break;
            }
            snakeParts.Add(new SnakePart
            {
                Position = new Point(nextX, nextY),
                IsHead = true
            });
            DrawSnake();
            DoCollisionCheck();
        }
        private void StartGame()
        {
            foreach (SnakePart snakeBodyPart in snakeParts)
            {
                if (snakeBodyPart.Element != null)
                    GameArea.Children.Remove(snakeBodyPart.Element);
            }
            snakeParts.Clear();
            if (snakeFood != null)
                GameArea.Children.Remove(snakeFood);

            // Reset stuff
            score = 0;
            snakeCount = SnakeStartCount;
            snakeDirection = Direction.Right;
            snakeParts.Add(new SnakePart() { Position = new Point(snakeSquareSize * 5, snakeSquareSize * 5) });
            gameTickTimer.Interval = TimeSpan.FromMilliseconds(SnakeStartSpeed);
            DrawSnake();
            DrawFood();
            gameTickTimer.IsEnabled=true;
        }
        private Point GetNextFoodPosition()
        {
            int maxX = (int)(GameArea.ActualWidth / SnakeSquareSize);
            int maxY = (int)(GameArea.ActualHeight / SnakeSquareSize);

            // 优化1：使用循环代替递归
            while (true)
            {
                int foodX = rnd.Next(0, maxX) * SnakeSquareSize;
                int foodY = rnd.Next(0, maxY) * SnakeSquareSize;

                bool isOverlapping = false;
                foreach (SnakePart snakePart in snakeParts)
                {
                    if (snakePart.Position.X == foodX && snakePart.Position.Y == foodY)
                    {
                        isOverlapping = true;
                        break; // 跳出foreach
                    }
                }

                // 优化2：如果食物位置有效，直接返回
                if (!isOverlapping)
                {
                    return new Point(foodX, foodY);
                }
            }
        }

        private void DrawFood() 
        {
            Point FoodPoint = GetNextFoodPosition();
            snakeFood=new Ellipse() { Width=snakeSquareSize, Height=snakeSquareSize ,Fill=foodColor};
            GameArea.Children.Add(snakeFood);
            Canvas.SetTop(snakeFood, FoodPoint.Y);
            Canvas.SetLeft(snakeFood, FoodPoint.X);
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            Direction originalDirection = snakeDirection;
            switch(e.Key)
            {
                case Key.Up:
                    if(snakeDirection!=Direction.Down)
                    {
                        snakeDirection = Direction.Up;
                    }
                    break;
                case Key.Down:
                    if(snakeDirection!=Direction.Up)
                    {
                        snakeDirection = Direction.Down;
                    }
                    break;
                case Key.Left:
                    if(snakeDirection!=Direction.Right)
                    {
                        snakeDirection = Direction.Left;
                    }
                    break;
                case Key.Right:
                    if(snakeDirection!=Direction.Left)
                    {
                        snakeDirection = Direction.Right;
                    }
                    break;
                case Key.Space:
                    StartGame();
                    break;
            }
            if(originalDirection!=snakeDirection)
            {
                MoveSnake();
            }
        }
        private void DoCollisionCheck()
        {
            SnakePart snakeHead = snakeParts[snakeParts.Count - 1];
            if(snakeHead.Position.X<0||snakeHead.Position.X>=GameArea.ActualWidth||snakeHead.Position.Y<0||snakeHead.Position.Y>=GameArea.ActualHeight)
            {
                EndGame();
            }
            for(int i=0;i<snakeParts.Count-1;i++)
            {
                if(snakeHead.Position==snakeParts[i].Position)
                {
                    EndGame();
                }
            }
            if(snakeHead.Position.X==Canvas.GetLeft(snakeFood)&&snakeHead.Position.Y==Canvas.GetTop(snakeFood))
            {
                EatSnakeFood();
            }
        }

        private void EatSnakeFood()
        {
            snakeCount++;
            score++;
            GameArea.Children.Remove(snakeFood);
            DrawFood(); 
            UpdateGameStatus();
        }

        private void UpdateGameStatus()
        {
            this.Title = "SnakeWPF - Score: " + score + " - Game speed: " + gameTickTimer.Interval.TotalMilliseconds;
        }

        private void EndGame()
        {
            gameTickTimer.IsEnabled = false;
            MessageBox.Show("Oooops, you died!\n\nTo start a new game, just press the Space bar...", "SnakeWPF");
        }
    }
}