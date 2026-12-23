using UnityEngine;

namespace TWIL
{
    /// <summary>Low-cost greybox streets and houses; art replacement is planned.</summary>
    public sealed class HavenwoodGenerator : MonoBehaviour
    {
        private void Start()
        {
            if (GameObject.Find("Havenwood Ground") != null) return;
            RenderSettings.ambientLight = new Color(0.16f, 0.18f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.055f, 0.065f, 0.085f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.012f;

            MakeCube("Havenwood Ground", new Vector3(0, -0.55f, 0), new Vector3(110, 1, 110),
                new Color(0.13f, 0.19f, 0.13f));
            MakeCube("Main Road", new Vector3(0, -0.02f, 0), new Vector3(9, 0.08f, 100),
                new Color(0.075f, 0.08f, 0.09f));
            MakeCube("Cross Street", new Vector3(0, 0.01f, 8), new Vector3(100, 0.08f, 8),
                new Color(0.075f, 0.08f, 0.09f));

            for (int i = 0; i < 10; i++)
            {
                float z = -42f + i * 9f;
                BuildHouse(new Vector3(-12f, 0f, z), i);
                BuildHouse(new Vector3(12f, 0f, z + 4f), i + 10);
                if (i % 2 == 0) BuildStreetLight(new Vector3(-5.8f, 0f, z));
            }

            // Distant tree line makes the town feel isolated.
            for (int i = 0; i < 36; i++)
            {
                float angle = i * Mathf.PI * 2f / 36f;
                Vector3 p = new Vector3(Mathf.Cos(angle) * 48f, 0f, Mathf.Sin(angle) * 48f);
                var trunk = MakeCube("Tree Trunk", p + Vector3.up, new Vector3(0.55f, 2f, 0.55f),
                    new Color(0.12f, 0.09f, 0.07f));
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Tree Crown";
                crown.transform.position = p + Vector3.up * 3.2f;
                crown.transform.localScale = Vector3.one * 3.2f;
                crown.GetComponent<Renderer>().material.color = new Color(0.035f, 0.09f, 0.055f);
            }

            var moon = new GameObject("Sickly Moon");
            moon.transform.position = new Vector3(0, 34, 42);
            var moonLight = moon.AddComponent<Light>();
            moonLight.type = LightType.Directional;
            moonLight.color = new Color(0.48f, 0.56f, 0.72f);
            moonLight.intensity = 0.28f;
            moonLight.transform.rotation = Quaternion.Euler(28f, -25f, 0f);
        }

        private void BuildHouse(Vector3 p, int seed)
        {
            Color wall = seed % 3 == 0 ? new Color(0.28f, 0.27f, 0.25f) :
                         seed % 3 == 1 ? new Color(0.25f, 0.29f, 0.31f) : new Color(0.31f, 0.25f, 0.23f);
            MakeCube("Havenwood House", p + new Vector3(0, 2, 0), new Vector3(6, 4, 5), wall);
            MakeCube("Roof", p + new Vector3(0, 4.35f, 0), new Vector3(6.6f, 0.55f, 5.6f),
                new Color(0.09f, 0.075f, 0.07f));
            MakeCube("Front Door", p + new Vector3(0, 1.1f, -2.56f), new Vector3(0.95f, 2.2f, 0.12f),
                new Color(0.075f, 0.055f, 0.045f));
            for (int side = -1; side <= 1; side += 2)
                MakeCube("Dark Window", p + new Vector3(side * 1.9f, 2.4f, -2.58f),
                    new Vector3(1.05f, 1.05f, 0.1f), new Color(0.025f, 0.045f, 0.06f));
        }

        private void BuildStreetLight(Vector3 p)
        {
            MakeCube("Streetlight Pole", p + Vector3.up * 3f, new Vector3(0.12f, 6f, 0.12f),
                new Color(0.045f, 0.05f, 0.055f));
            var bulb = new GameObject("Streetlight");
            bulb.transform.position = p + new Vector3(0, 5.8f, 0);
            var light = bulb.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 10f;
            light.intensity = 1.1f;
            light.color = new Color(0.7f, 0.63f, 0.46f);
        }

        private GameObject MakeCube(string name, Vector3 position, Vector3 scale, Color color)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().material.color = color;
            return obj;
        }
    }
}
