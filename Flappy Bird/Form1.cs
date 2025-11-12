using Flappy_Bird.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird
{
    public partial class Form1 : Form
    {
        Bird bird;         // Объект птицы
        Pipe pipe1, pipe2; // Две трубы

        Bitmap bmp;         // Буфер для рисования на PictureBox
        private Graphics myGraphics;
        Image Background;   // Фоновое изображение

        private float gravity;      // Текущая сила гравитации птицы
        private int pipeSpeed = 2;  // Скорость движения труб
        private int score = 0;      // Количество пройденных труб

        Timer timer;       // Таймер для обновления игры

        // Кнопки Start, Pause и Label для счета
        private Button btnStart;
        private Button btnPause;
        private Label lblScore;

        private bool gameRunning = false; // Флаг активности игры

        public Form1()
        {
            InitializeComponent();

            this.Size = new Size(650, 700);

            // Создаем Bitmap для PictureBox и Graphics для рисования
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            myGraphics = Graphics.FromImage(bmp);
            pictureBox1.Image = bmp;

            Background = Properties.Resources.Background; // Загружаем фон

            // Настраиваем таймер
            timer = new Timer();
            timer.Interval = 7;            // Обновление каждые 7 мс
            timer.Tick += Timer_Tick;      // Метод, который вызывается каждый тик

            // Создаем Label для счета
            lblScore = new Label()
            {
                Text = "Score: 0",
                Location = new Point(200, 15),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            this.Controls.Add(lblScore);

            // Подписка на клик мыши по PictureBox для "подлета" птицы
            pictureBox1.MouseClick += PictureBox1_MouseClick;

            // Инициализация объектов птицы и труб
            Instantiate();
        }

        // Метод для создания/сброса объектов игры
        private void Instantiate()
        {
            bird = new Bird(200, 200);        // Создаем птицу в позиции (200,200)
            pipe1 = new Pipe(400, -100, true); // Верхняя труба
            pipe2 = new Pipe(400, 300);      // Нижняя труба

            gravity = 0;       // Сброс гравитации
            score = 0;         // Сброс счета
            pipeSpeed = 2;     // Начальная скорость труб
            gameRunning = false; // Игра не активна до нажатия Start

            PaintScene();      // Рисуем начальную сцену
        }

        // Метод кнопки Force (можно удалить, если используем клик по PictureBox)
        private void button1_Click(object sender, EventArgs e)
        {
            gravity = 0;
            bird.gravityValue = -0.125f; // Птица "подлетает"
        }

        // Кнопка Pause
        private void button2_Click(object sender, EventArgs e)
        {
            gameRunning = false; // Останавливаем игру
            timer.Stop();        // Останавливаем таймер
        }

        // Кнопка Start
        private void button3_Click(object sender, EventArgs e)
        {
            gameRunning = true; // Игра активна
            timer.Start();      // Запускаем таймер
        }

        // Клик мыши по PictureBox — "подлет" птицы
        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (gameRunning)   // Поднятие работает только когда игра активна
            {
                gravity = 0;
                bird.gravityValue = -0.125f; // Птица подлетает вверх
            }
        }

        // Рисование сцены (фон, птица, трубы)
        private void PaintScene()
        {
            myGraphics.DrawImage(Background, 0, 0, pictureBox1.Width, pictureBox1.Height);

            myGraphics.DrawImage(bird.imgBird, bird.x, bird.y, bird.size, bird.size);
            myGraphics.DrawImage(pipe1.imgPipe, pipe1.x, pipe1.y, pipe1.sizeX, pipe1.sizeY);
            myGraphics.DrawImage(pipe2.imgPipe, pipe2.x, pipe2.y, pipe2.sizeX, pipe2.sizeY);

            pictureBox1.Refresh();
        }

        // Основной игровой цикл
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!gameRunning) return; // Если игра не активна — ничего не делаем

            // Проверка столкновения с землей
            if (bird.y > 500)
            {
                bird.isAlive = false;
                timer.Stop();
                gameRunning = false;
                MessageBox.Show($"Game Over!\nYour score: {score}");
                Instantiate(); // Перезапуск игры
                return;
            }

            // Проверка столкновения с трубами
            if (Collide(bird, pipe1) || Collide(bird, pipe2))
            {
                bird.isAlive = false;
                timer.Stop();
                gameRunning = false;
                MessageBox.Show($"Game Over!\nYour score: {score}");
                Instantiate();
                return;
            }

            // Обновление гравитации птицы
            if (bird.gravityValue != 0.1f)
                bird.gravityValue += 0.005f;

            gravity += bird.gravityValue;
            bird.y += gravity;

            // Двигаем трубы
            MovePipes();

            // Перерисовываем сцену
            PaintScene();
        }

        // Проверка столкновения птицы с трубой
        private bool Collide(Bird bird, Pipe pipe)
        {
            PointF delta = new PointF();
            delta.X = (bird.x + bird.size / 2) - (pipe.x + pipe.sizeX / 2);
            delta.Y = (bird.y + bird.size / 2) - (pipe.y + pipe.sizeY / 2);

            if (Math.Abs(delta.X) <= bird.size / 2 + pipe.sizeX / 2)
                if (Math.Abs(delta.Y) <= bird.size / 2 + pipe.sizeY / 2)
                    return true;
            return false;
        }

        // Движение труб
        private void MovePipes()
        {
            pipe1.x -= pipeSpeed;
            pipe2.x -= pipeSpeed;

            CreatePipes(); // Создание новых труб при уходе старых за экран
        }

        // Создание труб и обновление счета
        private void CreatePipes()
        {
            if (pipe1.x < -pipe1.sizeX) // Если труба ушла за экран
            {
                Random r = new Random();
                int newY = r.Next(-150, 0);       // Случайная высота верхней трубы
                pipe1 = new Pipe(650, newY, true); // Создаем новые трубы справа
                pipe2 = new Pipe(650, newY + 400);

                score++;                   // Увеличиваем счет
                lblScore.Text = $"Score: {score}"; // Обновляем Label

                // Бонус: после каждых 5 труб увеличиваем скорость
                if (score % 5 == 0)
                    pipeSpeed++;
            }
        }
    }
}

