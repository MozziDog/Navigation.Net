using System;
using System.Collections.Generic;
using TriangleNet.Geometry;

namespace Navigation.Net.Pathfinding
{
    public class NavGraph
    {
        private List<INavNode> _nodes = new List<INavNode>();
    
        public List<INavNode> Nodes => _nodes;
        
        public static NavGraph Build(List<Polygon> polygons, List<(Vertex, Vertex, double, double)>? links = null)
        {
            var navGraph = new NavGraph();
            
            // Add Nodes for merged polygons
            var convexNodes = new List<ConvexNode>();
            foreach (var poly in polygons)
            {
                var node = navGraph.AddConvexNode(poly);
                convexNodes.Add(node);
            }
        
            for(int i=0; i<polygons.Count; i++)
            {
                for (int j = 0; j < polygons.Count; j++)
                {
                    if (i == j) continue;

                    if (HertelMehlhorn.GetSharedEdge(polygons[i], polygons[j]) != null)
                    {
                        navGraph.AddConnection(convexNodes[i], convexNodes[j]);
                    }
                }
            }

            // Add Links to NavMesh
            if (links != null)
            {
                foreach (var link in links)
                {
                    (var src, var dst, var costFromSrc, var costFromDst) = link;
                    var srcNode = navGraph.AddLinkNode(src, costFromSrc);
                    var dstNode = navGraph.AddLinkNode(dst, costFromDst);
                    LinkNode.Tie(srcNode, dstNode); 
                    
                    var srcNeighbor = navGraph.GetNodeOfArea(src);
                    var dstNeighbor = navGraph.GetNodeOfArea(dst);
                    if (srcNeighbor == null || dstNeighbor == null)
                        throw new Exception("Both src and dst point of the link must be in NavMesh");
                    
                    navGraph.AddConnection(srcNode, srcNeighbor);
                    navGraph.AddConnection(dstNode, dstNeighbor);
                    navGraph.AddConnection(srcNode, dstNode);
                }
            }

            return navGraph;
        }

        private ConvexNode AddConvexNode(Polygon polygon)
        {
            var node = new ConvexNode(polygon);
            _nodes.Add(node);
            return node;
        }

        private LinkNode AddLinkNode(Vertex point, double cost)
        {
            var node = new LinkNode(point, cost);
            _nodes.Add(node);
            return node;
        }

        private bool AddConnection(INavNode node1, INavNode node2)
        {
            if (node1 == null || node2 == null)
                throw new NullReferenceException("[NavGraph] One or All of nodes to connect is null");
        
            if (!_nodes.Contains(node1) || !_nodes.Contains(node2))
                return false;
        
            node1.AddConnection(node2);
            node2.AddConnection(node1);
            return true;
        }

        public ConvexNode? GetNodeOfArea(Point point)
        {
            if(_nodes == null || _nodes.Count == 0)
                throw new Exception("[NavGraph] Cannot find nearest node in empty NavGarph");

            foreach (var node in _nodes)
            {
                if(node is ConvexNode convexNode && convexNode.IsBoundaryContains(point))
                    return convexNode;
            }
        
            return null;
        }
    }
}