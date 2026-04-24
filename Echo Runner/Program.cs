using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace EchoRunner
{
    public class GameForm : Form
    {
        Timer timer = new Timer();

        enum State
        {
            Menu,
            Playing,
            GameOver,
            Win
        }

        State gameState = State.Menu;

        RectangleF player;
        float velX = 0;
        float velY = 0;
        bool onGround = false;
        bool facingRight = true;

        bool leftPressed = false;
        bool rightPressed = false;
        bool jumpPressed = false;

        List<RectangleF> platforms = new List<RectangleF>();
        List<RectangleF> spikes = new List<RectangleF>();
        List<RectangleF> coins = new List<RectangleF>();
        List<MovingHazard> hazards = new List<MovingHazard>();

        RectangleF switchBox;
        RectangleF gate;
        RectangleF exitDoor;

        bool gateOpen = false;

        List<PointF> recording = new List<PointF>();
        List<PointF> echoPath = new List<PointF>();
        bool echoActive = false;
        int echoIndex = 0;

        int level = 1;
        int score = 0;
        int deaths = 0;
        float cameraX = 0;

        bool paused = false;
        List<Particle> particles = new List<Particle>();

        const float Gravity = 0.65f;
        const float MoveSpeed = 5.8f;
        const float JumpPower = -13.5f;
        const int MaxDeaths = 5;

        public GameForm()
        {
            Text = "Echo Runner Deluxe - Gonzalo Leon";
            Width = 1000;
            Height = 620;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(12, 16, 35);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            KeyDown += KeyDownHandler;
            KeyUp += KeyUpHandler;

            LoadLevel(1);

            timer.Interval = 16;
            timer.Tick += GameLoop;
            timer.Start();
        }

        void LoadLevel(int lvl)
        {
            paused = false;
            level = lvl;

            player = new RectangleF(80, 460, 38, 48);
            velX = 0;
            velY = 0;
            onGround = false;
            gateOpen = false;
            echoActive = false;
            echoIndex = 0;
            cameraX = 0;

            recording.Clear();
            echoPath.Clear();
            particles.Clear();

            platforms.Clear();
            spikes.Clear();
            coins.Clear();
            hazards.Clear();

            platforms.Add(new RectangleF(0, 540, 3000, 70));

            if (lvl == 1)
            {
                platforms.Add(new RectangleF(260, 460, 160, 24));
                platforms.Add(new RectangleF(530, 390, 160, 24));
                platforms.Add(new RectangleF(800, 460, 160, 24));
                platforms.Add(new RectangleF(1380, 460, 180, 24));

                spikes.Add(new RectangleF(440, 520, 90, 20));
                spikes.Add(new RectangleF(1080, 520, 110, 20));

                coins.Add(new RectangleF(310, 420, 24, 24));
                coins.Add(new RectangleF(585, 350, 24, 24));
                coins.Add(new RectangleF(855, 420, 24, 24));
                coins.Add(new RectangleF(1450, 420, 24, 24));

                hazards.Add(new MovingHazard(650, 505, 36, 36, 560, 760, 2.2f));

                switchBox = new RectangleF(950, 505, 80, 16);
                gate = new RectangleF(1250, 305, 45, 220);
                exitDoor = new RectangleF(1700, 450, 65, 85);
            }
            else if (lvl == 2)
            {
                platforms.Add(new RectangleF(250, 470, 150, 24));
                platforms.Add(new RectangleF(520, 410, 150, 24));
                platforms.Add(new RectangleF(800, 350, 150, 24));
                platforms.Add(new RectangleF(1100, 470, 160, 24));
                platforms.Add(new RectangleF(1700, 440, 180, 24));
                platforms.Add(new RectangleF(2000, 380, 160, 24));

                spikes.Add(new RectangleF(430, 520, 120, 20));
                spikes.Add(new RectangleF(700, 520, 110, 20));
                spikes.Add(new RectangleF(1370, 520, 150, 20));
                spikes.Add(new RectangleF(1880, 520, 90, 20));

                coins.Add(new RectangleF(305, 430, 24, 24));
                coins.Add(new RectangleF(580, 370, 24, 24));
                coins.Add(new RectangleF(860, 310, 24, 24));
                coins.Add(new RectangleF(1165, 430, 24, 24));
                coins.Add(new RectangleF(1770, 400, 24, 24));
                coins.Add(new RectangleF(2055, 340, 24, 24));

                hazards.Add(new MovingHazard(900, 315, 36, 36, 800, 950, 2.5f));
                hazards.Add(new MovingHazard(1740, 405, 36, 36, 1700, 1880, 2.8f));

                switchBox = new RectangleF(1180, 455, 95, 16);
                gate = new RectangleF(1580, 330, 45, 195);
                exitDoor = new RectangleF(2240, 450, 65, 85);
            }
            else if (lvl == 3)
            {
                platforms.Add(new RectangleF(250, 470, 150, 24));
                platforms.Add(new RectangleF(520, 405, 150, 24));
                platforms.Add(new RectangleF(800, 340, 150, 24));
                platforms.Add(new RectangleF(1080, 405, 150, 24));
                platforms.Add(new RectangleF(1360, 470, 190, 24));
                platforms.Add(new RectangleF(2050, 455, 190, 24));
                platforms.Add(new RectangleF(2350, 385, 170, 24));

                spikes.Add(new RectangleF(430, 520, 90, 20));
                spikes.Add(new RectangleF(690, 520, 90, 20));
                spikes.Add(new RectangleF(960, 520, 90, 20));
                spikes.Add(new RectangleF(1620, 520, 150, 20));
                spikes.Add(new RectangleF(2230, 520, 90, 20));
                spikes.Add(new RectangleF(2520, 520, 90, 20));

                coins.Add(new RectangleF(305, 430, 24, 24));
                coins.Add(new RectangleF(585, 365, 24, 24));
                coins.Add(new RectangleF(860, 300, 24, 24));
                coins.Add(new RectangleF(1145, 365, 24, 24));
                coins.Add(new RectangleF(1440, 430, 24, 24));
                coins.Add(new RectangleF(2110, 415, 24, 24));
                coins.Add(new RectangleF(2410, 345, 24, 24));

                hazards.Add(new MovingHazard(540, 370, 36, 36, 520, 670, 2.4f));
                hazards.Add(new MovingHazard(1090, 370, 36, 36, 1080, 1230, 2.6f));
                hazards.Add(new MovingHazard(2070, 420, 36, 36, 2050, 2240, 2.9f));

                switchBox = new RectangleF(1420, 455, 95, 16);
                gate = new RectangleF(1880, 330, 45, 195);
                exitDoor = new RectangleF(2700, 450, 65, 85);
            }
            else
            {
                gameState = State.Win;
            }
        }

        void GameLoop(object sender, EventArgs e)
        {
            if (gameState != State.Playing)
            {
                Invalidate();
                return;
            }

            if (paused)
            {
                Invalidate();
                return;
            }

            UpdatePlayer();
            UpdateEcho();
            UpdateHazards();
            UpdateParticles();
            CheckGameRules();
            UpdateCamera();

            Invalidate();
        }

        void UpdatePlayer()
        {
            velX = 0;

            if (leftPressed)
            {
                velX = -MoveSpeed;
                facingRight = false;
            }

            if (rightPressed)
            {
                velX = MoveSpeed;
                facingRight = true;
            }

            if (jumpPressed && onGround)
            {
                velY = JumpPower;
                onGround = false;
                //System.Media.SystemSounds.Beep.Play();
            }

            velY += Gravity;

            if (velY > 15)
                velY = 15;

            MovePlayerSafely(velX, velY);

            recording.Add(new PointF(player.X, player.Y));

            if (recording.Count > 320)
                recording.RemoveAt(0);
        }

        void MovePlayerSafely(float dx, float dy)
        {
            int steps = (int)Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)));

            if (steps < 1)
                steps = 1;

            float stepX = dx / steps;
            float stepY = dy / steps;

            onGround = false;

            for (int i = 0; i < steps; i++)
            {
                player.X += stepX;

                foreach (RectangleF p in platforms)
                {
                    if (player.IntersectsWith(p))
                    {
                        if (stepX > 0)
                            player.X = p.Left - player.Width;
                        else if (stepX < 0)
                            player.X = p.Right;
                    }
                }

                player.Y += stepY;

                foreach (RectangleF p in platforms)
                {
                    if (player.IntersectsWith(p))
                    {
                        if (stepY > 0)
                        {
                            player.Y = p.Top - player.Height;
                            velY = 0;
                            onGround = true;
                        }
                        else if (stepY < 0)
                        {
                            player.Y = p.Bottom;
                            velY = 0;
                        }
                    }
                }
            }
        }

        void UpdateEcho()
        {
            if (!echoActive || echoPath.Count == 0)
                return;

            echoIndex++;

            if (echoIndex >= echoPath.Count)
                echoIndex = 0;

            if (echoIndex < 0 || echoIndex >= echoPath.Count)
                return;

            RectangleF echoRect = GetEchoRect();

            if (echoRect.IntersectsWith(switchBox))
                gateOpen = true;
        }

        RectangleF GetEchoRect()
        {
            if (!echoActive || echoPath.Count == 0 || echoIndex < 0 || echoIndex >= echoPath.Count)
                return RectangleF.Empty;

            return new RectangleF(echoPath[echoIndex].X, echoPath[echoIndex].Y, 38, 48);
        }

        void UpdateHazards()
        {
            foreach (MovingHazard h in hazards)
                h.Update();
        }

        void UpdateParticles()
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                particles[i].Update();

                if (particles[i].Life <= 0)
                    particles.RemoveAt(i);
            }
        }

        void CheckGameRules()
        {
            bool shouldDie = false;

            gateOpen = false;

            RectangleF echoRect = GetEchoRect();

            if (!echoRect.IsEmpty && echoRect.IntersectsWith(switchBox))
                gateOpen = true;

            if (!gateOpen && player.IntersectsWith(gate))
            {
                if (velX > 0)
                    player.X = gate.Left - player.Width;
                else if (velX < 0)
                    player.X = gate.Right;
            }

            for (int i = coins.Count - 1; i >= 0; i--)
            {
                if (player.IntersectsWith(coins[i]))
                {
                    AddParticles(coins[i].X + coins[i].Width / 2, coins[i].Y + coins[i].Height / 2, Color.Gold);
                    coins.RemoveAt(i);
                    score += 100;
                }
            }

            foreach (RectangleF s in spikes)
            {
                if (player.IntersectsWith(s))
                {
                    shouldDie = true;
                    break;
                }
            }

            if (!shouldDie)
            {
                foreach (MovingHazard h in hazards)
                {
                    if (player.IntersectsWith(h.Bounds))
                    {
                        shouldDie = true;
                        break;
                    }
                }
            }

            if (player.Y > 700)
                shouldDie = true;

            if (shouldDie)
            {
                Die();
                return;
            }

            if (player.IntersectsWith(exitDoor))
            {
                score += 500;
                LoadLevel(level + 1);
                return;
            }
        }

        void Die()
        {
            deaths++;

            if (deaths >= MaxDeaths)
            {
                gameState = State.GameOver;
                return;
            }

            LoadLevel(level);
        }

        void UpdateCamera()
        {
            float targetCamera = player.X - 350;

            if (targetCamera < 0)
                targetCamera = 0;

            cameraX += (targetCamera - cameraX) * 0.12f;
        }

        void KeyDownHandler(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.P && gameState == State.Playing)
            {
                paused = !paused;
                return;
            }

            if (gameState == State.Menu && e.KeyCode == Keys.Enter)
            {
                score = 0;
                deaths = 0;
                level = 1;
                paused = false;
                LoadLevel(1);
                gameState = State.Playing;
                return;
            }

            if ((gameState == State.GameOver || gameState == State.Win) && e.KeyCode == Keys.Enter)
            {
                score = 0;
                deaths = 0;
                level = 1;
                paused = false;
                LoadLevel(1);
                gameState = State.Playing;
                return;
            }

            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
                leftPressed = true;

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
                rightPressed = true;

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.W || e.KeyCode == Keys.Up)
                jumpPressed = true;

            if (e.KeyCode == Keys.E && gameState == State.Playing && recording.Count > 40)
            {
                echoPath = new List<PointF>(recording);
                echoActive = true;
                echoIndex = 0;

                AddParticles(player.X + player.Width / 2, player.Y + player.Height / 2, Color.Cyan);
            }

            if (e.KeyCode == Keys.R && gameState == State.Playing)
            {
                LoadLevel(level);
            }

            if (e.KeyCode == Keys.Escape)
            {
                paused = false;
                gameState = State.Menu;
            }
        }

        void KeyUpHandler(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
                leftPressed = false;

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
                rightPressed = false;

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.W || e.KeyCode == Keys.Up)
                jumpPressed = false;
        }

        void AddParticles(float x, float y, Color color)
        {
            for (int i = 0; i < 22; i++)
                particles.Add(new Particle(x, y, color));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawBackground(g);

            if (gameState == State.Menu)
            {
                DrawMenu(g);
                return;
            }

            if (gameState == State.GameOver)
            {
                DrawGameOver(g);
                return;
            }

            if (gameState == State.Win)
            {
                DrawWin(g);
                return;
            }

            DrawGame(g);

            if (paused)
                DrawPause(g);
        }

        void DrawGame(Graphics g)
        {
            g.TranslateTransform(-cameraX, 0);

            foreach (RectangleF p in platforms)
                DrawRoundedRect(g, p, Color.FromArgb(70, 80, 115), Color.FromArgb(145, 170, 230), 8);

            foreach (RectangleF s in spikes)
                DrawSpike(g, s);

            foreach (RectangleF c in coins)
                DrawCoin(g, c);

            foreach (MovingHazard h in hazards)
                DrawHazard(g, h.Bounds);

            DrawRoundedRect(g, switchBox, gateOpen ? Color.LimeGreen : Color.Green, Color.White, 6);

            if (!gateOpen)
                DrawRoundedRect(g, gate, Color.DarkRed, Color.White, 8);
            else
                DrawRoundedRect(g, gate, Color.FromArgb(50, 255, 255, 255), Color.LightGray, 8);

            DrawExit(g, exitDoor);

            RectangleF echoRect = GetEchoRect();

            if (!echoRect.IsEmpty)
                DrawEcho(g, echoRect);

            foreach (Particle p in particles)
                DrawParticle(g, p);

            DrawPlayer(g, player);

            g.ResetTransform();

            DrawHUD(g);
        }

        void DrawMenu(Graphics g)
        {
            using (Brush glow = new SolidBrush(Color.FromArgb(55, 0, 180, 255)))
                g.FillEllipse(glow, 190, 50, 620, 200);

            DrawCentered(g, "ECHO RUNNER", 62, 90, Brushes.White);
            DrawCentered(g, "DELUXE", 30, 170, Brushes.DeepSkyBlue);
            DrawCentered(g, "Created by Gonzalo Leon", 20, 220, Brushes.LightGray);

            RectangleF box = new RectangleF(250, 285, 500, 245);

            using (Brush b = new SolidBrush(Color.FromArgb(185, 5, 10, 30)))
                g.FillRectangle(b, box);

            using (Pen p = new Pen(Color.DeepSkyBlue, 3))
                g.DrawRectangle(p, box.X, box.Y, box.Width, box.Height);

            DrawCentered(g, "PRESS ENTER TO START", 24, 310, Brushes.White);
            DrawCentered(g, "A / D or Arrows  = Move", 15, 365, Brushes.LightGray);
            DrawCentered(g, "Space / W / Up  = Jump", 15, 395, Brushes.LightGray);
            DrawCentered(g, "E  = Spawn Echo Clone", 15, 425, Brushes.Cyan);
            DrawCentered(g, "P  = Pause", 15, 455, Brushes.LightGray);
            DrawCentered(g, "R  = Restart Level", 15, 485, Brushes.LightGray);
        }

        void DrawHUD(Graphics g)
        {
            using (Brush b = new SolidBrush(Color.FromArgb(190, 0, 0, 0)))
                g.FillRectangle(b, 0, 0, Width, 86);

            using (Font f = new Font("Segoe UI", 12, FontStyle.Bold))
            {
                g.DrawString("Echo Runner Deluxe - Gonzalo Leon", f, Brushes.White, 15, 10);
                g.DrawString("Level: " + level, f, Brushes.DeepSkyBlue, 15, 45);
                g.DrawString("Score: " + score, f, Brushes.Gold, 120, 45);
                g.DrawString("Echo: " + (recording.Count > 40 ? "Ready" : "Recording"), f, Brushes.Cyan, 390, 45);
                g.DrawString("Goal: Echo on switch -> open gate", f, Brushes.LightGray, 560, 45);
            }

            DrawHealthBar(g);
        }

        void DrawHealthBar(Graphics g)
        {
            int maxHealth = MaxDeaths;
            int currentHealth = MaxDeaths - deaths;

            Rectangle outline = new Rectangle(245, 45, 115, 18);
            Rectangle fill = new Rectangle(247, 47, Math.Max(0, (int)(111 * (currentHealth / (float)maxHealth))), 14);

            using (Pen p = new Pen(Color.White, 2))
                g.DrawRectangle(p, outline);

            using (Brush b = new SolidBrush(currentHealth <= 1 ? Color.Red : Color.LimeGreen))
                g.FillRectangle(b, fill);

            using (Font f = new Font("Segoe UI", 9, FontStyle.Bold))
                g.DrawString("HP", f, Brushes.White, 250, 27);
        }

        void DrawPause(Graphics g)
        {
            using (Brush b = new SolidBrush(Color.FromArgb(185, 0, 0, 0)))
                g.FillRectangle(b, ClientRectangle);

            DrawCentered(g, "PAUSED", 54, 220, Brushes.White);
            DrawCentered(g, "Press P to Resume", 22, 300, Brushes.DeepSkyBlue);
            DrawCentered(g, "ESC returns to menu", 16, 345, Brushes.LightGray);
        }

        void DrawGameOver(Graphics g)
        {
            DrawCentered(g, "GAME OVER", 56, 220, Brushes.White);
            DrawCentered(g, "Final Score: " + score, 24, 300, Brushes.Gold);
            DrawCentered(g, "Press ENTER to Restart", 22, 355, Brushes.DeepSkyBlue);
        }

        void DrawWin(Graphics g)
        {
            DrawCentered(g, "YOU BEAT ECHO RUNNER", 46, 200, Brushes.White);
            DrawCentered(g, "Created by Gonzalo Leon", 22, 270, Brushes.DeepSkyBlue);
            DrawCentered(g, "Final Score: " + score, 26, 330, Brushes.Gold);
            DrawCentered(g, "Press ENTER to Play Again", 20, 390, Brushes.White);
        }

        void DrawBackground(Graphics g)
        {
            using (LinearGradientBrush bg = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(10, 14, 32),
                Color.FromArgb(25, 30, 60),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bg, ClientRectangle);
            }

            using (Pen p = new Pen(Color.FromArgb(35, 80, 140, 220), 1))
            {
                for (int x = -100; x < Width + 200; x += 80)
                    g.DrawLine(p, x, 0, x - 180, Height);

                for (int y = 80; y < Height; y += 90)
                    g.DrawLine(p, 0, y, Width, y - 40);
            }
        }

        void DrawPlayer(Graphics g, RectangleF r)
        {
            DrawRoundedRect(g, r, Color.DeepSkyBlue, Color.White, 8);

            using (Brush eye = new SolidBrush(Color.White))
            {
                float eyeX = facingRight ? r.Right - 12 : r.Left + 7;
                g.FillEllipse(eye, eyeX, r.Y + 12, 6, 6);
            }
        }

        void DrawEcho(Graphics g, RectangleF r)
        {
            using (Brush glow = new SolidBrush(Color.FromArgb(70, 0, 220, 255)))
                g.FillEllipse(glow, r.X - 12, r.Y - 12, r.Width + 24, r.Height + 24);

            using (Brush b = new SolidBrush(Color.FromArgb(120, 0, 220, 255)))
                g.FillRectangle(b, r);

            using (Pen p = new Pen(Color.Cyan, 2))
                g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);
        }

        void DrawParticle(Graphics g, Particle p)
        {
            int alpha = Math.Max(0, Math.Min(200, p.Life * 7));

            using (Brush b = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                g.FillEllipse(b, p.X - 4, p.Y - 4, 8, 8);
        }

        void DrawCoin(Graphics g, RectangleF r)
        {
            using (Brush b = new SolidBrush(Color.Gold))
                g.FillEllipse(b, r);

            using (Pen p = new Pen(Color.White, 2))
                g.DrawEllipse(p, r.X, r.Y, r.Width, r.Height);
        }

        void DrawHazard(Graphics g, RectangleF r)
        {
            using (Brush b = new SolidBrush(Color.Crimson))
                g.FillEllipse(b, r);

            using (Pen p = new Pen(Color.White, 2))
            {
                g.DrawEllipse(p, r.X, r.Y, r.Width, r.Height);
                g.DrawLine(p, r.X + 6, r.Y + r.Height / 2, r.Right - 6, r.Y + r.Height / 2);
                g.DrawLine(p, r.X + r.Width / 2, r.Y + 6, r.X + r.Width / 2, r.Bottom - 6);
            }
        }

        void DrawExit(Graphics g, RectangleF r)
        {
            using (Brush glow = new SolidBrush(Color.FromArgb(80, 255, 215, 0)))
                g.FillEllipse(glow, r.X - 15, r.Y - 15, r.Width + 30, r.Height + 30);

            DrawRoundedRect(g, r, Color.Gold, Color.White, 10);
        }

        void DrawSpike(Graphics g, RectangleF r)
        {
            int count = Math.Max(1, (int)(r.Width / 22));
            float w = r.Width / count;

            using (Brush b = new SolidBrush(Color.FromArgb(230, 75, 90)))
            {
                for (int i = 0; i < count; i++)
                {
                    PointF[] tri =
                    {
                        new PointF(r.X + i * w, r.Bottom),
                        new PointF(r.X + i * w + w / 2, r.Top),
                        new PointF(r.X + i * w + w, r.Bottom)
                    };

                    g.FillPolygon(b, tri);
                }
            }
        }

        void DrawRoundedRect(Graphics g, RectangleF r, Color fill, Color outline, int radius)
        {
            using (GraphicsPath path = RoundedRect(r, radius))
            {
                using (Brush b = new SolidBrush(fill))
                    g.FillPath(b, path);

                using (Pen p = new Pen(outline, 2))
                    g.DrawPath(p, path);
            }
        }

        GraphicsPath RoundedRect(RectangleF rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        void DrawCentered(Graphics g, string text, int size, int y, Brush brush)
        {
            using (Font f = new Font("Segoe UI", size, FontStyle.Bold))
            {
                SizeF s = g.MeasureString(text, f);
                g.DrawString(text, f, brush, (Width - s.Width) / 2, y);
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameForm());
        }
    }

    public class MovingHazard
    {
        public RectangleF Bounds;
        float minX;
        float maxX;
        float speed;
        int direction = 1;

        public MovingHazard(float x, float y, float w, float h, float minX, float maxX, float speed)
        {
            Bounds = new RectangleF(x, y, w, h);
            this.minX = minX;
            this.maxX = maxX;
            this.speed = speed;
        }

        public void Update()
        {
            Bounds.X += speed * direction;

            if (Bounds.X < minX)
            {
                Bounds.X = minX;
                direction = 1;
            }

            if (Bounds.Right > maxX)
            {
                Bounds.X = maxX - Bounds.Width;
                direction = -1;
            }
        }
    }

    public class Particle
    {
        public float X;
        public float Y;
        public float VX;
        public float VY;
        public int Life = 30;
        public Color Color;

        static Random rand = new Random();

        public Particle(float x, float y, Color color)
        {
            X = x;
            Y = y;
            Color = color;
            VX = (float)(rand.NextDouble() * 6 - 3);
            VY = (float)(rand.NextDouble() * 6 - 3);
        }

        public void Update()
        {
            X += VX;
            Y += VY;
            VY += 0.08f;
            Life--;
        }
    }
}