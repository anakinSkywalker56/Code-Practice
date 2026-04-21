public class SinglyLinkedList{
   Node head, tail;
   int size = 0;
   boolean isTail = false, isHead = false;
   int tailCount = 0, headCount = 0;
   int print;
   
   public void addToHead(int item){
      Node newNode = new Node(item);
      if(head == null){
         head = tail = newNode;
      } else {
         newNode.next = head;
         head = newNode;
      }
      size++;
      headCount++;
   }
   
   public void removeHead(){
      if(head != null){
         head = head.next;
         if(head == null)
            tail = null;
         size--;
      }
   }
   
   public void removeTail(){
      if(tail != null){
         tail = tail.next;
         if(tail == null)
            head = null;
         size--;
         
      }
   }
   
   public void printForward(){
      System.out.println(isHead + " "+ isTail + " " + print);
      if(isTail == false){
            Node current = head;
            while(current != null){
            System.out.print(current.item + " ");
            current = current.next;
         }
      } 
      else if (isHead == false){
            Node current = tail;
            while(current != null){
            System.out.print(current.item + " ");
            current = current.next;
         }
      } 
      else if (isHead == true && isTail == true){
         System.out.print("Illegal!");
      }
      
   }
   
   // public void printBackward(){
//       Node current = tail;
//       while(current != null){
//          System.out.print(current.item + " ");
//          current = current.next;
//       }
//    }
   
   public void menu(){
      System.out.println("""
         \n\n-------MENU-------
         1. Add to Head
         2. Add to Tail
         3. Remove from Head
         4. Remove from Tail
         5. Print first element
         6. Print last element
         7. Print forward
         8. Exit
         """);
   }
   
   public void addToTail(int item){
      Node newNode = new Node(item);
      if(tail == null){
         head = tail = newNode;
      } else {
         newNode.next = tail;
         tail = newNode;
      }
      size++;
      tailCount++;
      //print = tailCount;
   }
   public boolean addTail(){
      if(tailCount >= 2){
         isTail = isHead = true;
      }
      return false;
   }
   public boolean addHead(){
      print = tailCount;
      if(headCount >= 2){
         //print = tailCount;
         if(tailCount > 0){
            isTail = isHead = true;
         }
            
      }
      return false;
   }
}