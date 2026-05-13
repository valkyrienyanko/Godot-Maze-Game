using Godot;

public partial class Player : CharacterBody2D
{
    float speed = 100.0f;
	bool GameOver = false;
	bool Win = false;

   [Export]
	public GameOverLayer GameOverScreen {get; set;}
	[Export]
	public WinLayer WinScreen {get; set;}

	Vector2 startingPos = new Vector2(74, 13);
	public void HandleMovement()
	{
		Vector2 direction = Vector2.Zero;
        if (Input.IsKeyPressed(Key.W))
        {
            direction.Y -= 1; 
        }
        if (Input.IsKeyPressed(Key.S))
        {
            direction.Y += 1;
        } 
        if (Input.IsKeyPressed(Key.D))
        {
            direction.X += 1;
        }
        if (Input.IsKeyPressed(Key.A))
        {
            direction.X -= 1;
        }

        Velocity = speed * direction;

        MoveAndSlide();
	}
    public override void _PhysicsProcess(double delta)
    {
		if (GameOver == false && Win == false)
		{
			HandleMovement();	
		}

		if (GetSlideCollisionCount() > 0)
		{
			KinematicCollision2D collision = GetSlideCollision(0);
			Node collider = (Node)collision.GetCollider();

			if (collider.IsInGroup("Walls"))
			{
				if (GameOverScreen != null)
				{
					GameOverScreen.TriggerGameOver();
					GameOver = true;
				}
			}

			if (collider.Name == "Objective")
			{
				WinScreen.TriggerWin();
				Win = true;
			}
		}

		if (Win == true || GameOver == true)
		{
			if (Input.IsKeyPressed(Key.R))
			{
				Position = startingPos;
				GameOverScreen.RestartGame();
				GameOver = false;
				WinScreen.RestartGame();
				Win = false;
			}	
		}
    }
}
