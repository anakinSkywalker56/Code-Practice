public class StackClass{
   StackNode head;
   StackNode tail;
   
   StackClass(){
      head = null;
      tail = null;
   }
   
   StackClass(StackNode head, StackNode tail){
      this.head = head;
      this.tail = tail;
   }
   
   //check if empty
   public boolean isEmpty(){
      if(head == null && tail == null){
         return true;
      }
      return false;  
   }
   
   //push
   public void push(int info){
      StackNode newNode = new StackNode(null, info, null);
   
      if(isEmpty()){
         System.out.println(newNode.info + " is added to the stack");
         head = newNode;
         tail = newNode;
         return;
      }
      else {
         tail.next = newNode;
         newNode.previous = tail;
         tail = newNode;
         System.out.println(newNode.info + " is added to the stack");
      }
   }
   
   //pop
   public void pop(){
      StackNode curr = tail;
      if(curr.previous == null){
         System.out.println(tail.info + " is removed from the stack");
         tail = null;
         head = null;
      }
      curr = curr.previous;
      curr.next = null;
      tail.previous = null;
      
      System.out.println(tail.info + " is removed from the stack");
      tail = curr;
   }
   
   //top
   public int top(){
      return tail.info;
   }
   
   //print
   public void print(){
      StackNode curr =tail;
      
      while(curr != null){
         System.out.println(curr.info);
         curr = curr.previous;
      }
   }
}