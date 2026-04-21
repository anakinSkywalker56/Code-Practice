// Node 2

public class Node{
   int item;
   Node prev, next;
   public Node(Node prev, int item, Node next){
      this.prev = prev;
      this.next = next;
      this.item = item;
   }
   
}