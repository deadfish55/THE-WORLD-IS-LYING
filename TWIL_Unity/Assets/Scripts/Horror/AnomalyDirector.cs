using UnityEngine;

namespace TWIL
{
    public sealed class AnomalyDirector : MonoBehaviour
    {
        public float shiftInterval = 60f;
        private float timer;
        private int shiftCount;
        private string latestEvent = "Something is wrong with this town.";

        public string LatestEvent => latestEvent;
        public float TimeToShift => Mathf.Max(0f, shiftInterval - timer);

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer < shiftInterval) return;
            timer = 0f;
            shiftCount++;
            TriggerShift();
        }

        private void TriggerShift()
        {
            int eventId = Random.Range(0, 5);
            switch (eventId)
            {
                case 0:
                    RenderSettings.fogDensity = Random.Range(0.018f, 0.045f);
                    latestEvent = "THE AIR HAS BECOME TOO THICK.";
                    break;
                case 1:
                    RenderSettings.ambientLight = new Color(0.035f, 0.025f, 0.04f);
                    latestEvent = "YOU FEEL SOMETHING WATCHING FROM THE HOUSES.";
                    break;
                case 2:
                    RenderSettings.fogColor = new Color(0.12f, 0.025f, 0.035f);
                    latestEvent = "THE SKY IS NOT THE SAME COLOR.";
                    break;
                case 3:
                    MoveOneHouse();
                    latestEvent = "A HOUSE IS NOT WHERE YOU LEFT IT.";
                    break;
                default:
                    FlickerLights();
                    latestEvent = "SOMETHING MOVED WHEN YOU BLINKED.";
                    break;
            }

            Debug.Log($"Reality shift {shiftCount}: {latestEvent}");
        }

        private void MoveOneHouse()
        {
            var houses = GameObject.FindGameObjectsWithTag("Untagged");
            foreach (var house in houses)
            {
                if (house.name != "Havenwood House") continue;
                house.transform.position += new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));
                break;
            }
        }

        private void FlickerLights()
        {
            foreach (var light in FindObjectsOfType<Light>())
            {
                if (light.type == LightType.Point && Random.value > 0.35f)
                    light.enabled = !light.enabled;
            }
        }
    }
}
