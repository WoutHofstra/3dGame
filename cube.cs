using System.Collections.Generic;
using System.Numerics;

namespace _3dGame
{
    public class Cube
    {
        public List<Vector> Corners { get; set; }

        public static Cube MakeCube(Vector origin)
        {
            var x = origin.X;
            var y = origin.Y;
            var z = origin.Z;

            List<Vector> corners = new List<Vector>
            {
                origin,
                new Vector(x + 4, y, z),
                new Vector(x + 4, y, z + 4),
                new Vector(x, y, z + 4),
                new Vector(x, y + 4, z),
                new Vector(x + 4, y + 4, z),
                new Vector(x + 4, y + 4, z + 4),
                new Vector(x, y + 4, z + 4),
            };

            return new Cube
            {
                Corners = corners
            };
        }
    }

    public class MakeCube
    {
        
    }

    public class CubeTests
    {
        public Cube TestCube()
        {
            List<Vector> corners = new List<Vector>
            {
                new Vector(1, -2, 5),
                new Vector(5, -2, 5),
                new Vector(5, -2, 9),
                new Vector(1, -2, 9),
                new Vector(1, 2, 5),
                new Vector(5, 2, 5),
                new Vector(5, 2, 9),
                new Vector(1, 2, 9),
            };

            

            return new Cube
            {
                Corners = corners
            };
        }
    }
}