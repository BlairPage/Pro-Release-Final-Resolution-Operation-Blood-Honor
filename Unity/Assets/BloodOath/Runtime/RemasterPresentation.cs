using UnityEngine;

namespace BloodOath
{
    // Optional additive soundtrack upgrade. The original gameplay and audio controller remain intact.
    // If an asset is missing, the original soundtrack continues to work.
    public sealed class RemasterPresentation : MonoBehaviour
    {
        private OathGame game;
        private AudioSource music;
        private Transform arena;
        private AudioClip replacement;
        private int selected = -99;
        private float nextCheck;
        private const string ResourcePrefix = "Audio/Remaster/";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (FindFirstObjectByType<RemasterPresentation>() != null) return;
            var layer = new GameObject("Blood Oath - Remaster Presentation");
            DontDestroyOnLoad(layer);
            layer.AddComponent<RemasterPresentation>();
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + .20f;

            if (game != OathGame.Instance || music == null)
            {
                game = OathGame.Instance;
                if (game == null) return;
                arena = game.transform.Find("Arena world");
                foreach (var source in game.GetComponents<AudioSource>())
                {
                    if (source.loop) { music = source; break; }
                }
                selected = -99;
            }
            if (arena == null || music == null || !music.isPlaying) return;

            int mission = 0;
            for (int i = 1; i <= 9; i++)
            {
                var sortie = arena.Find("Sortie " + i);
                if (sortie != null && sortie.gameObject.activeInHierarchy) mission = i;
            }
            if (selected != mission)
            {
                selected = mission;
                replacement = Resources.Load<AudioClip>(ResourcePrefix +
                    (mission == 0 ? "menu" : "score-" + mission.ToString("00")));
            }
            // The pre-existing controller owns volume, mute, pause, timing and game state.
            // Only switch actively playing background music, never unpause it here.
            if (replacement == null || music.clip == replacement) return;
            music.clip = replacement;
            music.Play();
        }
    }
}
