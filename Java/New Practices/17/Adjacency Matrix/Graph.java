import java.util.*;

public class Graph{

   // declare
   ArrayList<Node> nodes;
   int[][] matrix;
   
   // constructor
   public Graph(int size){
      nodes = new ArrayList<>();
      matrix = new int[size][size];
   }
   
   /* Methods used in this program
   addNode(Node node){}
   addEdge(int src, int dst){}
   checkEdge(int src, int dst){}
   print()
   */
   
   public void addNode(Node node){
      nodes.add(node);
   }                     //row      col
   public void addEdge(int src, int dst){
      matrix[src][dst] = 1;
   }                          //row      col
   public boolean checkEdge(int src, int dst){
      if(matrix[src][dst] == 1) return true;  // if there is an edge
      
      return false;
   }
   
   public void print(){
      System.out.print("   ");
      for(Node node : nodes){
         System.out.print(node.data + " ");
      }
      System.out.println("\n");
   
      for(int i=0; i < matrix.length; i++){
         System.out.print(nodes.get(i).data + "  ");
         for(int j=0; j < matrix[i].length; j++) {
            System.out.print(matrix[i][j] + " ");
         }
         System.out.println();
      }
   }
}