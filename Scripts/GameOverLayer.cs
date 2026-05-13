using Godot;

public partial class GameOverLayer: CanvasLayer
{
    public override void _Ready()
    {
        Visible = false;
    }


	public void TriggerGameOver()
	{
		Visible = true;
	}

	public void RestartGame()
	{
		Visible = false;
	}
}