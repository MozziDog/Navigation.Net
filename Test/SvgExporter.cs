using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Navigation.Net.Pathfinding;
using TriangleNet.Geometry;
using TriangleNet.Rendering.Text;

namespace Navigation.Net.Test
{
    public class SvgExporter
    {
        private const float MARGIN_RATIO = 0.05f;
    
        private StringBuilder _sb;
        private int _width;
        private int _height;
        private int _x_offset;
        private int _y_offset;
    
        private float? _scale;
    
        private SvgExporter() { }
    
        public static SvgExporter GetExporter(int width = 800)
        {
            var ret = new SvgExporter
            {
                _sb = new StringBuilder(),
                _width = width
            };

            return ret;
        }
    
        public SvgExporter CalculateScale(NavMesh navMesh)
        {
            var polygons = navMesh.MergedPolygons;
            
            var bounds = CalculateBounds(polygons);
            var margin = MARGIN_RATIO * (float)bounds.Width;
            _scale = _width / ((float)bounds.Width + 2 * margin);
            _height = (int)((bounds.Height + 2 * margin) * _scale + 0.5);
            _x_offset = -(int)((bounds.Left - margin) * _scale - 0.5);
            _y_offset = (int)((bounds.Top + margin) * _scale + 0.5);

            return this;
        }
    
        private Rectangle CalculateBounds(List<Polygon> polygons)
        {
            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;

            foreach (var poly in polygons)
            {
                foreach (var p in poly.Points)
                {
                    if (p.X < minX) minX = p.X;
                    if (p.Y < minY) minY = p.Y;
                    if (p.X > maxX) maxX = p.X;
                    if (p.Y > maxY) maxY = p.Y;
                }
            }
        
            if (minX > maxX) 
                return new Rectangle(0, 0, 10, 10);

            return new Rectangle(minX, minY, maxX - minX, maxY - minY);
        }

        public SvgExporter DrawPolygon(Polygon polygon)
        {
            if (_scale == null)
                _scale = 50f;
            float scale = _scale.Value;
        
            // Draw all edges as single <path>

            var format = CultureInfo.InvariantCulture;
        
            var segments = polygon.Segments;
            foreach (var segment in segments)
            {
                var x0 = _scale * segment.GetVertex(0).X;
                var x1 = _scale * segment.GetVertex(1).X;
                var y0 = _scale * segment.GetVertex(0).Y;
                var y1 = _scale * segment.GetVertex(1).Y;
            
                _sb.Append("\t<path d=\"");
                // Move to P0
                _sb.Append(string.Format(format, "M {0:0.#},{1:0.#} ", x0, y0));
            
                // Draw to P1
                _sb.Append(string.Format(format, "L {0:0.#},{1:0.#} ", x1, y1));
                _sb.Append("\" style=\"stroke:#c2c2c2; fill:none; stroke-linejoin:bevel;\"/>\n");
            }
        
            // 스타일 지정: 검은색 선, 채우기 없음

            return this;
        }

        public SvgExporter DrawConvex(List<Polygon> polygons, bool drawCenterOfMass = false)
        {
            if(_scale == null) 
                throw new Exception("Polygon data must be set before draw svg.");
            float scale = _scale.Value;
        
            // Draw all edges as single <path>
            _sb.Append("\t<path d=\"");

            var format = CultureInfo.InvariantCulture;
        
            foreach (var poly in polygons)
            {
                var points = poly.Points;
                if (points.Count < 2) continue;

                // Move to first point
                double x = scale * points[0].X;
                double y = scale * points[0].Y;
        
                _sb.Append(string.Format(format, "M {0:0.#},{1:0.#} ", x, y));

                // Line to subsequent points
                for (int k = 1; k < points.Count; k++)
                {
                    x = scale * points[k].X;
                    y = scale * points[k].Y;
                    _sb.Append(string.Format(format, "L {0:0.#},{1:0.#} ", x, y));
                }

                _sb.Append("Z ");
            }

            // 스타일 지정: 검은색 선, 채우기 없음
            _sb.AppendLine("\" style=\"stroke:#c2c2c2; fill:none; stroke-linejoin:bevel;\"/>");

            if (drawCenterOfMass)
            {
                _sb.AppendLine("\t<g style=\"fill: #FF4500; stroke: white; stroke-width: 0.5px;\">");
            
                int totalPoints = polygons.Count;
            
                float circle_size = 1.5f;

                if (totalPoints < 100) 
                    circle_size = 3;
                else if (totalPoints < 500) 
                    circle_size = 2;
            
                foreach (var p in polygons)
                {
                    Point com = p.GetCenterOfMass();
                
                    double x = scale * com.X;
                    double y = scale * com.Y;
                
                    _sb.AppendLine(
                        string.Format(format, 
                            "\t\t<circle cx=\"{0:0.#}\" cy=\"{1:0.#}\" r=\"{2:0.#}\" />",
                            x, y, circle_size)
                    );
                }

                _sb.AppendLine("\t</g>");
            }
        
            return this;
        }
    
        public SvgExporter DrawPoints(List<Polygon> polygons)
        {
            if(_scale == null) 
                throw new Exception("Polygon data must be set before draw svg.");
            float scale = _scale.Value;
        
            _sb.AppendLine("\t<g style=\"fill: #006400; stroke: white; stroke-width: 0.5px;\">");

            var points = new HashSet<Point>();
            foreach (var poly in polygons)
            foreach(var p in poly.Points)
                points.Add(p);
            int totalPoints = points.Count;
            
            float circle_size = 1.5f;

            if (totalPoints < 100) 
                circle_size = 3;
            else if (totalPoints < 500) 
                circle_size = 2;

            var format = CultureInfo.InvariantCulture;
        
            foreach (var p in points)
            {
                double x = scale * p.X;
                double y = scale * p.Y;
                
                _sb.AppendLine(string.Format(format, "\t\t<circle cx=\"{0:0.#}\" cy=\"{1:0.#}\" r=\"{2:0.#}\" />",
                    x, y, circle_size));
            }

            _sb.AppendLine("\t</g>");
        
            return this;
        }
    
        public SvgExporter DrawNavGraph(NavGraph navGraph)
        {
            if (navGraph == null)
                return this;
        
            float scale = _scale.Value;
        
            _sb.Append("\t<path d=\"");

            var format = CultureInfo.InvariantCulture;
        
            foreach (var node1 in navGraph.Nodes)
            {
                foreach (var node2 in node1.Adj)
                {
                    var p1 = node1.Point;
                    var p2 = node2.Point;
                    
                    var x1 = scale * p1.X;
                    var y1 = scale * p1.Y;
                    var x2 = scale * p2.X;
                    var y2 = scale * p2.Y;
                    _sb.Append(string.Format(format, "M {0:0.#},{1:0.#} L {2:0.#},{3:0.#} ", 
                        x1, y1, x2, y2));
                }
            }
            
            _sb.AppendLine("\" style=\"stroke:#aaaaff; fill:none; stroke-linejoin:bevel;\"/>");

            return this;
        }

        public SvgExporter DrawPath(List<Point> points)
        {
            if(_scale == null) 
                throw new Exception("Polygon data must be set before draw svg.");
            float scale = _scale.Value;
        
            _sb.Append("\t<path d=\"");

            var format = CultureInfo.InvariantCulture;
        
            for(int j=1; j<points.Count; j++)
            {
                var p1 = points[j-1];
                var p2 = points[j];
                
                var x1 = scale * p1.X;
                var y1 = scale * p1.Y;
                var x2 = scale * p2.X;
                var y2 = scale * p2.Y;
                _sb.Append(string.Format(format, "M {0:0.#},{1:0.#} L {2:0.#},{3:0.#} ", 
                    x1, y1, x2, y2));
            }
            
            _sb.AppendLine("\" style=\"stroke:#f00000; fill:none; stroke-linejoin:bevel; stroke-width:2px;\"/>");
        
            return this;
        }

        public void SaveAs(string filename)
        {
            // Check file name
            if (string.IsNullOrWhiteSpace(filename))
            {
                filename = $"mesh-{DateTime.Now:yyyy-M-d-hh-mm-ss}.svg";
            }

            if (!filename.EndsWith(".svg"))
            {
                filename = Path.ChangeExtension(filename, ".svg");
            }

            using (var writer = new FormattingStreamWriter(filename))
            {
                writer.WriteLine("<svg version=\"1.1\" xmlns=\"http://www.w3.org/2000/svg\"");
                writer.WriteLine("\twidth=\"{0}px\" height=\"{1}px\"", _width, _height);
                writer.WriteLine("\tviewBox=\"0 0 {0} {1}\">", _width, _height);

                writer.WriteLine("\t<rect width=\"100%\" height=\"100%\" fill=\"white\"/>");

                writer.WriteLine("<g transform=\"translate({0}, {1}) scale(1,-1)\">", _x_offset, _y_offset);
            
                writer.Write(_sb);
            
                writer.WriteLine("</g>");
                writer.WriteLine("</svg>");
            }
        
            Console.WriteLine($"SVG Exported: {filename}");
        }
    }
}