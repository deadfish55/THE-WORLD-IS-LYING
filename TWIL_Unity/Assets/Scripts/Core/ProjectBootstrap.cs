using UnityEngine;

namespace TWIL
{
    /// <summary>Creates the playable runtime foundation when the scene is otherwise empty.</summary>
    public sealed class ProjectBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureWorld()
        {
            if (FindObjectOfType<ProjectBootstrap>() != null) return;
            new GameObject("TWIL Project Bootstrap").AddComponent<ProjectBootstrap>();
        }

        private void Awake()
        {
            if (FindObjectOfType<FirstPersonExplorer>() == null)
            {
                var player = new GameObject("Player");
                player.transform.position = new Vector3(0f, 1.1f, -8f);
                var controller = player.AddComponent<CharacterController>();
                controller.height = 1.8f;
                controller.radius = 0.32f;
                controller.center = new Vector3(0f, 0f, 0f);
                player.AddComponent<FirstPersonExplorer>();
            }

            if (FindObjectOfType<HavenwoodGenerator>() == null)
                new GameObject("Havenwood Generator").AddComponent<HavenwoodGenerator>();
            if (FindObjectOfType<AnomalyDirector>() == null)
                new GameObject("Anomaly Director").AddComponent<AnomalyDirector>();
            if (FindObjectOfType<HorrorHUD>() == null)
                new GameObject("Horror HUD").AddComponent<HorrorHUD>();
        }
    }
}
