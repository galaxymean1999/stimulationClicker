namespace stimulationClicker {
	internal class GS {
		public GS(Size clientsize) {
			stimulationCount = 0;

			stimulationPerClick = 1;

			stimulationPerWallHit = 1;

			dvdSoundOn = false;

			raining = false;

			criticalHits = false;

			clientSize = clientsize;
		}

		private Size clientSize;

		public int stimulationCount;

		public int stimulationPerClick;
		public int stimulationPerWallHit;

		// Prices
		public int dvdPrice = 3;
		public int morePerHitPrice = 100;
		public int morePerClickPrice = 25;

		public const int criticalHitPrice = 75;
		public const int titlePrice = 25;
		public const int dvdSoundPrice = 150;
		public const int rainPrice = 300;

		public bool dvdSoundOn;

		public bool raining;

		public bool criticalHits;

		public List<DVD> dvdList = new List<DVD>();

		public List<UpgradeButton> upgradeButtons = new List<UpgradeButton>();

		public string[] PurchaseUpgrade(string type) {
			string[] returnValue = new string[2];

			switch (type) {
				case "dvd":
					if (stimulationCount >= dvdPrice) {
						dvdList.Add(new DVD(Random.Shared.Next(5, clientSize.Width - DVD.width - 5), Random.Shared.Next(5, clientSize.Height - DVD.height - 5), 2, 1, clientSize));

						stimulationCount -= dvdPrice;

						dvdPrice = (int)(4.0 / 3.0 * dvdPrice);
					}

					returnValue[0] = "";
					returnValue[1] = $"DVD\n{dvdPrice}";
					break;
				case "morePerClick":
					if (stimulationCount >= morePerClickPrice) {
						stimulationCount -= morePerClickPrice;

						stimulationPerClick++;

						morePerClickPrice = (int)(2 * morePerClickPrice);
					}

					returnValue[0] = "";
					returnValue[1] = $"Click+\n{morePerClickPrice}";
					break;
				case "morePerWallHit":
					if (stimulationCount >= morePerHitPrice) {
						stimulationCount -= morePerHitPrice;

						stimulationPerWallHit++;

						morePerHitPrice = (3 * morePerHitPrice);

						returnValue[0] = "morePerWallHit";
						break;
					}

					returnValue[0] = "";
					returnValue[1] = $"DHit+\n{morePerHitPrice}";
					break;
				case "dvdSound":
					if (stimulationCount >= dvdSoundPrice) {
						stimulationCount -= dvdSoundPrice;

						dvdSoundOn = true;

						returnValue[0] = "dvdSound";
						returnValue[1] = "";
						break;
					}

					returnValue[0] = "";
					returnValue[1] = $"Sound\n{dvdSoundPrice}";
					break;
				case "rain":
					if (stimulationCount >= rainPrice) {
						stimulationCount -= rainPrice;

						raining = true;

						returnValue[0] = "rain";
						break;
					}

					returnValue[0] = "";
					returnValue[1] = $"Rain\n{rainPrice}";
					break;
				case "title":
					if (stimulationCount >= titlePrice) {
						stimulationCount -= titlePrice;

						returnValue[0] = "title";
						break;
					}

					returnValue[0] = "";
					returnValue[1] = $"Title\n{titlePrice}";
					break;
				case "critHits":
					if (stimulationCount >= criticalHitPrice) {
						stimulationCount -= criticalHitPrice;

						criticalHits = true;

						returnValue[0] = "critHits";
						break;
					}

					returnValue[0] = "";
					returnValue[1] = $"CritHit\n{GS.criticalHitPrice}";
					break;
			}

			return returnValue;
		}
	}
}
