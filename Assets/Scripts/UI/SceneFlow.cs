using GrandNocturne.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandNocturne.UI
{
    public static class SceneFlow
    {
        public const string MainMenuScene = "MainMenu";
        public const string ChapterScene = "LaughingHouse";

        public static void StartNewGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(ChapterScene);
        }

        public static void RestartChapter()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(ChapterScene);
        }

        public static void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuScene);
        }

        public static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
