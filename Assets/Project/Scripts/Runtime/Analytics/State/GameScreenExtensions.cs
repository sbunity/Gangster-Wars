namespace SBabchuk.Runtime.Analytics
{
    public static class GameScreenExtensions
    {
        public static GameScreen ToGameScreen(this string sceneName)
            => sceneName switch
            {
                nameof(Scene.MainScene) => GameScreen.Hub,
                nameof(Scene.GarageScene) => GameScreen.Garage,
                nameof(Scene.LevelSelect) => GameScreen.LevelSelect,
                nameof(Scene.GameScene) => GameScreen.Battle,
                _ => GameScreen.Loading
            };
    }
}
