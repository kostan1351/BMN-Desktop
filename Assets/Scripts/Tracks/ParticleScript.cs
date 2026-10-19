using UnityEngine;

namespace XMLParser
{
    public class Particle : MonoBehaviour
    {

        public Track track;
        private float startT;
        private float endT;
        public static int MAXTIME = 50;
        public static int TIMESCALE = 2;

        Vector3 interpolate(Point[] points, float t)
        {
            if (points.Length == 1) return new Vector3(points[0].x, points[0].y, points[0].z);
            Point prev = points[0];
            Point curr = prev;
            int i = 0;
            do
            {
                i++;
                prev = curr;
                curr = points[i];
            } while (curr.t < t);
            Vector3 prevpos = new Vector3(prev.x, prev.y, prev.z);
            Vector3 currpos = new Vector3(curr.x, curr.y, curr.z);
            return (prevpos * (curr.t - t) + currpos * (t - prev.t)) / (curr.t - prev.t);


        }
        
        void Start()
        {
            startT = track.points[0].t;
            endT = track.points[track.points.Length - 1].t;
        }

        
        void Update()
        {
            float T = Time.time*TIMESCALE % MAXTIME;
            if ((startT > T) || (endT < T))
            {
                transform.localScale = new Vector3(0, 0, 0);
            }
            else
            {
                transform.localScale = new Vector3(5, 5, 5);
                transform.position = interpolate(track.points, T);
            }

        }
    }
}
