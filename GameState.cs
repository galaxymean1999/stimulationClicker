namespace stimulationClicker {
	internal class GS {
		public GS(Size clientsize) {
			stimulationCount = 0;

			stimulationPerClick = 1;

			stimulationPerWallHit = 1;

			dvdSoundOn = false;
			raining = false;
			criticalHits = false;
			cornerHits = false;

			clientSize = clientsize;

			dvdList = new List<DVD>();
			upgradeButtons = new List<UpgradeButton>();

			dvdPrice = 3;
			morePerClickPrice = 25;
			morePerHitPrice = 100;
		}

		private Size clientSize;

		public int stimulationCount;

		public int stimulationPerClick;
		public int stimulationPerWallHit;

		// Prices
		public int dvdPrice;
		public int morePerHitPrice;
		public int morePerClickPrice;

		public const int criticalHitPrice = 75;
		public const int titlePrice = 25;
		public const int dvdSoundPrice = 150;
		public const int rainPrice = 300;
		public const int dvdCornerHitPrice = 400;

		public bool dvdSoundOn;

		public bool raining;

		public bool criticalHits;

		public bool cornerHits;

		public List<DVD> dvdList;

		public List<UpgradeButton> upgradeButtons;

		public bool CheckIfWon() {
			if (stimulationCount >= 2500) {
				return true;
			}
			else {
				return false;
			}
		}

		public string[] PurchaseUpgrade(string type) {
			string[] returnValue = new string[2];
			returnValue[0] = "";
			returnValue[1] = "";

			switch (type) {
				case "dvd":
					if (stimulationCount >= dvdPrice) {
						dvdList.Add(new DVD(Random.Shared.Next(5, clientSize.Width - DVD.width - 5), Random.Shared.Next(5, clientSize.Height - DVD.height - 5), 2, 1, clientSize));

						stimulationCount -= dvdPrice;

						dvdPrice = (int)(4.0 / 3.0 * dvdPrice);
					}

					returnValue[1] = $"DVD\n{dvdPrice}";
					break;
				case "morePerClick":
					if (stimulationCount >= morePerClickPrice) {
						stimulationCount -= morePerClickPrice;

						stimulationPerClick++;

						morePerClickPrice = (int)(2 * morePerClickPrice);
					}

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

					returnValue[1] = $"DHit+\n{morePerHitPrice}";
					break;
				case "dvdSound":
					if (stimulationCount >= dvdSoundPrice) {
						stimulationCount -= dvdSoundPrice;

						dvdSoundOn = true;

						returnValue[0] = "dvdSound";
						break;
					}

					returnValue[1] = $"Sound\n{dvdSoundPrice}";
					break;
				case "rain":
					if (stimulationCount >= rainPrice) {
						stimulationCount -= rainPrice;

						raining = true;

						returnValue[0] = "rain";
						break;
					}

					returnValue[1] = $"Rain\n{rainPrice}";
					break;
				case "title":
					if (stimulationCount >= titlePrice) {
						stimulationCount -= titlePrice;

						returnValue[0] = "title";
						break;
					}

					returnValue[1] = $"Title\n{titlePrice}";
					break;
				case "critHits":
					if (stimulationCount >= criticalHitPrice) {
						stimulationCount -= criticalHitPrice;

						criticalHits = true;

						returnValue[0] = "critHits";
						break;
					}

					returnValue[1] = $"CritHit\n{GS.criticalHitPrice}";
					break;
				case "dvdCornerHit":
					if (stimulationCount >= dvdCornerHitPrice) {
						stimulationCount -= dvdCornerHitPrice;

						cornerHits = true;

						returnValue[0] = "dvdCornerHit";
						break;
					}

					returnValue[1] = $"Cornr\n{dvdCornerHitPrice}";
					break;
			}

			return returnValue;
		}
	}
}
