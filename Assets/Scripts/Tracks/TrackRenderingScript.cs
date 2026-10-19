using UnityEngine;
namespace XMLParser
{
    public class CubeScript : MonoBehaviour
    {
        const float MINENERGYCUTOFF = 0.00f;

        const bool ISANIMATED = true;
        const bool ISVISIBLETRACKS = false;
        private LineRenderer lineRenderer;
        public GameObject linePrefab;
        public GameObject animPrefab;

        void Start()
        {
            DataChain data = XMLParserScript.ParseXMLData();
            Track[] tracks = data.events[0].tracks;

            
            foreach (Track track in tracks)
            {
                if ((track.energy < MINENERGYCUTOFF))
                    continue;

                if (ISANIMATED) {
                    GameObject instParticle = Instantiate(animPrefab);
                    instParticle.GetComponent<MeshRenderer>().enabled = true;
                    Particle particle = instParticle.GetComponent<Particle>();
                    particle.track = track;
                    particle.enabled = true;
                    
                    Renderer renderer = instParticle.GetComponent<Renderer>();
                    
                    renderer.material.color = PickColor(track.name);

                }

                

                
                int vertexCount = track.points.Length;
                Vector3[] vertices = new Vector3[vertexCount];
                int i = 0;

                
               
                GameObject line = Instantiate(linePrefab);
                lineRenderer = line.GetComponent<LineRenderer>();
                

                foreach (Point point in track.points)
                {
                    
                    vertices[i] = new Vector3(point.x, point.y, point.z);
                    i++;
                    
                }
                if (ISVISIBLETRACKS)
                    DrawPoly(vertices, vertexCount);

            }

        }

        void DrawPoly(Vector3[] vertexPositions, int vertices)
        {
            lineRenderer.loop = false;
            lineRenderer.positionCount = vertices;
            lineRenderer.SetPositions(vertexPositions);
        }

        Color PickColor(string name)
        {
            switch (name)
            {
                case "neutron":
                    return Color.grey;
                case "proton":
                    return Color.red;
                case "Alpha":
                    return Color.violet;
                case "e-":
                    return Color.blue;
                case "gamma":
                    return Color.yellow;
                default:
                    return Color.black;
            }
        }

    }

    
}