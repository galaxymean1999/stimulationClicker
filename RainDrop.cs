namespace stimulationClicker {
	internal class RainDrop {
		public RainDrop(int xPos, int yPos, int fallSpeed, int dropLength, Size size) {
			x = xPos;
			y = yPos;
			speed = fallSpeed;
			length = dropLength;

			clientSize = size;
		}

		public int x;
		public int y;

		public int speed;

		public int length;
		public const int width = 3;

		private Size clientSize;

		public void fall(float dt) {
			y += (int)(speed * dt);

			if (y > clientSize.Height) {
				y = -length;
			}
		}
	}
}
