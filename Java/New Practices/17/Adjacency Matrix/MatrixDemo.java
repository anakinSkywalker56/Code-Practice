public class MatrixDemo{
   public static void main(String[] args){
      Graph graph = new Graph(5);
                            //set size
      
      graph.addNode(new Node('A'));
      graph.addNode(new Node('B'));
      graph.addNode(new Node('C'));
      graph.addNode(new Node('D'));
      graph.addNode(new Node('E'));
      
      graph.addEdge(0,1);  // A >> B
      graph.addEdge(1,2);  
      graph.addEdge(2,3);
      graph.addEdge(2,4);  // C >> E
      graph.addEdge(4,0);  
      graph.addEdge(4,2);
      
      graph.print();
   }
}