using System.Collections.Generic;

namespace _3dGame
{
    public class Platform
    {
        public List<Cube> platform { get; set; }

        public static Platform MakePlatform()
        {
            var rows = 10;
            var columns = 10;

            var cubeList = new List<Cube>();

            for (var r = 0; r >= rows; r++)
            {
                for (var c = 0; c >= columns; c++)
                {
                    Cube myCube = Cube.MakeCube(new Vector(r, 0, c));
                    cubeList.Add(myCube);
                }
            }
            return new Platform
            {
                platform = cubeList
            };
        }
    }
}