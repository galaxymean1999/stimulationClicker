using System.Diagnostics;
using System.IO;
using System.Media;
using System.Windows.Media;
using Brush = System.Drawing.Brush;
using Color = System.Drawing.Color;

namespace stimulationClicker
{
	public partial class Form1 : Form {
		public Form1() {
			InitializeComponent();

			DoubleBuffered = true;

			l_stimulation = new Label();
			l_stimulation.Visible = false;

			dvdTexture = Image.FromFile("textures/DVD.png");
			dvdSound = new SoundPlayer("sounds/dvdSound.wav");

			string rainFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sounds/rain.wav");

			rainSound.Open(new Uri(rainFile));

			rainSound.MediaEnded += (s, e) => {
				rainSound.Position = TimeSpan.Zero;
				rainSound.Play();
			};

			rainDropBrush = new SolidBrush(Color.FromArgb(70, 0, 0, 255));

			sw.Start();

			gs = new GS(ClientSize);
		}

		GS gs;

		List<RainDrop> rainDrops = new List<RainDrop>();

		Label l_stimulation;

		Image dvdTexture;

		SoundPlayer dvdSound;

		MediaPlayer rainSound = new MediaPlayer();

		Brush rainDropBrush;

		Stopwatch sw = new Stopwatch();

		float dt = 0f;

		private void Update(object sender, EventArgs e) {
			dt = (float)sw.Elapsed.TotalMilliseconds / 10;
			sw.Restart();

			l_stimulation.Text = $"{gs.stimulationCount} stimulation";
			l_stimulation.Left = ClientSize.Width / 2 - l_stimulation.Width / 2;

			foreach (DVD d in gs.dvdList) {
				int wallHit = d.move(dt);

				if (wallHit > 0) {
					gs.stimulationCount += wallHit >= 2 && gs.cornerHits ? gs.stimulationPerWallHit * 10 : gs.stimulationPerWallHit;

					if (gs.dvdSoundOn) {
						dvdSound.Play();
					}
				}
			}

			if (gs.raining) {
				if (rainDrops.Count <= 0) {
					for (int i = 0; i < 250; i++) {
						int newx = Random.Shared.Next(0, ClientSize.Width - RainDrop.width);
						int newy = Random.Shared.Next(0, ClientSize.Height);
						int newlength = Random.Shared.Next(20, 25);
						int fallspeed = Random.Shared.Next(10, 15);

						rainDrops.Add(new RainDrop(newx, newy, fallspeed, newlength, ClientSize));
					}
				}

				foreach (RainDrop drop in rainDrops) {
					drop.fall(dt);
				}
			}

			if (gs.CheckIfWon()) {
				l_win.Visible = true;
				timer1.Enabled = false;
			}

			this.Invalidate();
		}

		private void Draw(object sender, PaintEventArgs e) {
			Graphics g = e.Graphics;

			foreach (DVD d in gs.dvdList) {
				g.DrawImage(dvdTexture, d.rect);
			}

			if (gs.raining) {
				foreach (RainDrop drop in rainDrops) {
					g.FillRectangle(rainDropBrush, drop.x, drop.y, RainDrop.width, drop.length);
				}
			}
		}

		private void b_click_Click(object sender, EventArgs e) {
			gs.stimulationCount += Random.Shared.Next(0, 100) <= 5 && gs.criticalHits ? gs.stimulationPerClick * 10 : gs.stimulationPerClick;

			if (gs.stimulationCount == 1 && !l_stimulation.Visible) {
				Controls.Add(l_stimulation);

				l_stimulation.Text = $"{gs.stimulationCount} stimulation";
				l_stimulation.Left = ClientSize.Width / 2 - l_stimulation.Width / 2;
				l_stimulation.Top = b_click.Bottom + 10;
				l_stimulation.BackColor = Color.Transparent;
				l_stimulation.Visible = true;
			}
			else if (gs.stimulationCount == 2 && !UpgradeButtonsContain("dvd")) {
				AddButton("dvd", $"DVD\n{gs.dvdPrice}");
			}
			else if (gs.stimulationCount == 9 && !UpgradeButtonsContain("morePerClick")) {
				AddButton("morePerClick", $"Click+\n{gs.morePerClickPrice}");
			}
			else if (gs.stimulationCount == 15 && !UpgradeButtonsContain("title") && this.Text != "Stimulation Clicker") {
				AddButton("title", $"Title\n{GS.titlePrice}");
			}
			else if (gs.stimulationCount >= 25 && !UpgradeButtonsContain("critHits") && !gs.criticalHits) {
				AddButton("critHits", $"CritHit\n{GS.criticalHitPrice}");
			}
			else if (gs.stimulationCount > 99 && !UpgradeButtonsContain("morePerWallHit") && gs.stimulationPerWallHit == 1) {
				AddButton("morePerWallHit", $"DHit+\n{gs.morePerHitPrice}");
			}
			else if (gs.stimulationCount > 150 && !UpgradeButtonsContain("dvdSound") && !gs.dvdSoundOn) {
				AddButton("dvdSound", $"Sound\n{GS.dvdSoundPrice}");
			}
			else if (gs.stimulationCount > 150 && !UpgradeButtonsContain("rain") && !gs.raining) {
				AddButton("rain", $"Rain\n{GS.rainPrice}");
			}
			else if (gs.stimulationCount > 300 && !UpgradeButtonsContain("dvdCornerHit") && !gs.cornerHits) {
				AddButton("dvdCornerHit", $"Cornr\n{GS.dvdCornerHitPrice}");
			}

			CenterButtons();
		}

		private void UpgradeButtonPressed(object sender, string type) {
			UpgradeButton btn = sender as UpgradeButton;

			if (btn == null) {
				return;
			}

			string[] retVal = gs.PurchaseUpgrade(type);

			switch (retVal[0]) {
				case "title":
					this.Text = "Stimulation Clicker";
					break;
				case "rain":
					rainSound.Play();
					break;
			}

			RemoveUpgradeButton(retVal[0]);
			btn.Text = retVal[1];
		}

		private void AddButton(string type, string title) {
			gs.upgradeButtons.Add(new UpgradeButton(type));

			gs.upgradeButtons.Last().Text = title;

			gs.upgradeButtons.Last().Top = l_stimulation.Bottom + 20;

			gs.upgradeButtons.Last().ButtonPressed += UpgradeButtonPressed;

			Controls.Add(gs.upgradeButtons.Last());
		}

		private void RemoveUpgradeButton(string type) {
			if (type == "") {
				return;
			}
			else if (type == "*") {
				foreach (UpgradeButton btn in gs.upgradeButtons) {
					Controls.Remove(btn);
				}

				gs.upgradeButtons = new List<UpgradeButton>();
			}
			else {
				int i = 0;

				foreach (UpgradeButton btn in gs.upgradeButtons) {
					if (btn.type == type) {
						Controls.Remove(btn);
						gs.upgradeButtons.RemoveAt(i);

						CenterButtons();

						break;
					}

					i++;
				}
			}
				
		}

		private bool UpgradeButtonsContain(string type) {
			foreach (UpgradeButton btn in gs.upgradeButtons) {
				if (btn.type == type) {
					return true;
				}
			}
			return false;
		}

		private void CenterButtons() {
			int count = gs.upgradeButtons.Count >= 5 ? 5 : gs.upgradeButtons.Count;
			const int spacing = 10;
			int width = count * UpgradeButton.width + spacing * (count - 1);

			for (int i = 0; i < gs.upgradeButtons.Count; i++) {
				if (i == 0) {
					gs.upgradeButtons[i].Left = ClientSize.Width / 2 - width / 2;
					gs.upgradeButtons[i].Visible = true;
				}
				else if (i < count) {
					gs.upgradeButtons[i].Left = gs.upgradeButtons[i - 1].Left + spacing + gs.upgradeButtons[i].Width;
					gs.upgradeButtons[i].Visible = true;
				}
				else {
					gs.upgradeButtons[i].Visible = false;
				}
			}
		}

		private void TurnOffAllSound() {
			dvdSound.Stop();
			rainSound.Stop();
			rainSound.Position = TimeSpan.Zero;
		}

		private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
			rainDropBrush.Dispose();
			dvdTexture.Dispose();
			dvdSound.Dispose();
			rainSound.Close();
		}

		private void b_reset_Click(object sender, EventArgs e) {
			RemoveUpgradeButton("*");

			gs = new GS(ClientSize);

			TurnOffAllSound();

			Controls.Remove(l_stimulation);
			l_stimulation.Visible = false;

			l_win.Visible = false;
		}
	}
}
