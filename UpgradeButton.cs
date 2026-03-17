namespace stimulationClicker {
	internal class UpgradeButton : Button {
		public UpgradeButton(string btntype) {
			type = btntype;

			this.Width = width;
			this.Height = height;

			this.Top = 350;

			this.Click += Upgrade_click;
		}

		public string type = "";

		public const int width = 50;
		public const int height = 50;

		public EventHandler<string> ButtonPressed;

		private void Upgrade_click(object sender, EventArgs e) {
			UpgradeButton upgradeButton = sender as UpgradeButton;

			if (upgradeButton != null) {
				ButtonPressed?.Invoke(upgradeButton, upgradeButton.type);
			}
		}
	}
}
