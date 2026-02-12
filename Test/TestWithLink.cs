using System.Collections.Generic;
using Navigation.Net.Pathfinding;
using TriangleNet.Geometry;

namespace Navigation.Net.Test
{
    public class TestWithLink : ITest
    {
        public bool Run(bool print = false)
        {
            NavMesh mesh = new NavMesh();
            mesh.AddSurface(TestBasic.MakeSquare(5, 15, 10 , 30));
        
            (var pointList, var src, var dst) = MakeObstacle(5, 5, 2, 1);
            mesh.AddObstacle(pointList);
            mesh.AddLink(src, dst, 1.0);
            var toDisable = src;
        
            (pointList, src, dst) = MakeObstacle(3, 12, 2, 1);
            mesh.AddObstacle(pointList);
            mesh.AddLink(src, dst, 3.0);
        
            (pointList, src, dst) = MakeObstacle(7, 12, 2, 1);
            mesh.AddObstacle(pointList);
            mesh.AddLink(src, dst, 3.0);
        
            (pointList, src, dst) = MakeObstacle(5, 15, 2, 1);
            mesh.AddObstacle(pointList);
            mesh.AddLink(src, dst, 3.0);
        
            mesh.BuildNavMesh();
        
            mesh.SetLinkEnable(toDisable, false);

        
            var start = new Point(5, 1);
            var end = new Point(5, 30);
            var result = Pathfind.Run(start, end, mesh);

            if (print)
            {
                SvgExporter.GetExporter()
                    .CalculateScale(mesh)
                    .DrawConvex(mesh.MergedPolygons)
                    .DrawNavGraph(mesh.Graph)
                    .DrawPath(result)
                    .SaveAs("Test_WithLink_Result.svg");
            }

            return true;
        }
    
        public (List<Point>, Point, Point) MakeObstacle(float centerX, float centerY, float width, float length)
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

            var linkSrc = new Point(centerX, minY - 1.0);
            var linkDest = new Point(centerX, maxY + 1.0);

            return (points, linkSrc, linkDest);
        }
    }
}