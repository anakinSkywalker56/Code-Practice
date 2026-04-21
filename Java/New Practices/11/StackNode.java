public class StackNode {
   int info;
   StackNode previous;
   StackNode next;
   
   public StackNode() {
      previous = null;
      next = null;
   }
   
   public StackNode(StackNode previous, int info, StackNode next){
      this.previous = previous;
      this.info = info;
      this.next = next;
   }
}