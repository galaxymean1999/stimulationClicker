namespace stimulationClicker {
	public class DVD {
		public DVD(int xPos, int yPos, int xspeed, int yspeed, Size clientSize) {
			size = clientSize;

			rect.X = xPos;
			rect.Y = yPos;

			xSpeed = xspeed;
			ySpeed = yspeed;

			rect.Width = width;
			rect.Height = height;
		}

		public int xSpeed;
		public int ySpeed;

		public const int width = 136;
		public const int height = 62;

		public Rectangle rect = new Rectangle();

		public Brush color = new SolidBrush(Color.FromArgb(255, 0, 0, 0));

		private Size size;

		public int move(float dt) {
			rect.X += (int)(xSpeed * dt);
			rect.Y += (int)(ySpeed * dt);

			int hitWall = 0;

			if (rect.X < 0) {
				xSpeed *= -1;
				rect.X = 0;
				hitWall++;
			}
			if (rect.Y < 0) {
				ySpeed *= -1;
				rect.Y = 0;
				hitWall++;
			}
			if (rect.X > size.Width - width) {
				xSpeed *= -1;
				rect.X = size.Width - width;
				hitWall++;
			}
			if (rect.Y > size.Height - height) {
				ySpeed *= -1;
				rect.Y = size.Height - height;
				hitWall++;
			}

			return hitWall;
		}
	}
}
