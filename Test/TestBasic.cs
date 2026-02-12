using System.Collections.Generic;
using Navigation.Net.Math;
using Navigation.Net.Pathfinding;
using TriangleNet.Geometry;
using TriangleNet.Meshing;
using TriangleNet.Rendering.Text;

namespace Navigation.Net.Test
{
    public class TestBasic : ITest
    {
        public bool Run(bool print = false)
        {
            NavMesh mesh = new NavMesh();
            mesh.AddSurface(MakeSquare(5, 15, 10 , 30));
            mesh.AddObstacle(MakeSquare(5, 5, 2, 1));
            mesh.AddObstacle(MakeSquare(3, 12, 2, 1));
            mesh.AddObstacle(MakeSquare(7, 12, 2, 1));
            mesh.AddObstacle(MakeSquare(5, 15, 2, 1));
        
            mesh.BuildNavMesh();
        
            var start = new Point(5, 1);
            var end = new Point(5, 30);
            var result = Pathfind.Run(start, end, mesh);

            if (print)
            {
                SvgExporter.GetExporter()
                    .CalculateScale(mesh)
                    .DrawConvex(mesh.MergedPolygons)
                    .DrawPath(result)
                    .SaveAs("Test_NoLink_Result.svg");
            }

            return true;
        }

        public static List<Point> MakeSquare(float centerX, float centerY, float width, float length)
        {
            float minX = centerX - width / 2; 
            float maxX = centerX + width / 2;
            float minY = centerY - length / 2;
            float maxY = centerY + length / 2;

            var points = new List<Point>();
            points.Add(new Point(minX, minY));
            points.Add(new Point(maxX, minY));
            points.Add(new Point(maxX, maxY));
            points.Add(new Point(minX, maxY));

            return points;
        }
    }
}