using UnityEngine;

namespace TWIL
{
    public sealed class HorrorHUD : MonoBehaviour
    {
        private GUIStyle label;
        private GUIStyle title;

        private void OnGUI()
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = new Color(0.78f, 0.8f, 0.82f) } };
                title = new GUIStyle(label) { fontSize = 19, fontStyle = FontStyle.Bold };
            }

            var player = FindObjectOfType<FirstPersonExplorer>();
            var director = FindObjectOfType<AnomalyDirector>();
            GUI.Label(new Rect(22, 18, 420, 30), "HAVENWOOD  /  FIELD RECORDING 01", title);
            GUI.Label(new Rect(22, 48, 400, 24), "F  FLASHLIGHT     SHIFT  SPRINT     ESC  RELEASE MOUSE", label);
            if (director != null)
            {
                GUI.Label(new Rect(22, Screen.height - 54, 480, 24),
                    $"NEXT REALITY SHIFT  {director.TimeToShift:00}s", label);
                GUI.Label(new Rect(22, Screen.height - 30, 760, 24), director.LatestEvent, label);
            }
            if (player != null && !player.FlashlightOn)
                GUI.Label(new Rect(Screen.width - 210, 20, 190, 30), "FLASHLIGHT: OFF", title);
            GUI.Label(new Rect(Screen.width * 0.5f - 3, Screen.height * 0.5f - 3, 10, 10), "+", label);
        }
    }
}
