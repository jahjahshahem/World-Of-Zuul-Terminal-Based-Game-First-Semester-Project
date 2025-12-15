/* Node class for modeling graphs
 */

class Node {
  protected string name;
  // Dictionary to keep track of which edges (doors, exits, etc) are connected to which nodes (rooms/spaces).
  protected Dictionary<string, Node> edges = new Dictionary<string, Node>();
  
  public Node (string name) {
    this.name = name;
  }
  
  // Function to get name of a node.
  public String GetName () {
    return name;
  }
  
  // Function to add an edge (door/exit) to a room/node.
  public void AddEdge (string name, Node node) {
    edges.Add(name, node);
  }

  // Function to use/follow an exit/edge.
  public virtual Node? FollowEdge (string direction) {
    // Check if provided direction is a number.
    if (int.TryParse(direction, out int index)) {
      // Check if the index is within the range of the edges.
      if (index > 0 && index <= edges.Count) {
        return edges.Values.ElementAt(index-1);
      }
    }

    // Make sure the direction is valid (exists) otherwise return null.
    if (edges.ContainsKey(direction)==false) {
      // Check if edge exists as a value in the dictionary instead.
      foreach (KeyValuePair<string, Node> edge in edges) {
        if (edge.Value.GetName().ToLower() == direction.ToLower()) {
          return edge.Value;
        }
      }
      return null;
    };

    return edges[direction];
  }

  // Function to get a list of all the exits/edges.
  public List<string> GetEdges () {
    return edges.Keys.ToList();
  }
}

