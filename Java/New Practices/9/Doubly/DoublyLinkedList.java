// Doubly

public class DoublyLinkedList{
   Node tail, head;
   static int size = 0;
   
   public DoublyLinkedList(){
      tail = head = null;
   }
   
   public void removeHead(){
      head = head.next;
      head.prev = null;
   }
   public void addToHead(int item){
      if(head == null && tail == null){
         Node newNode = new Node(null,item,null);
         head = newNode;
         tail = newNode;
      } else {
         Node newNode = new Node(null,item,head);
         head = newNode;
         head.next.prev = newNode;
      }
      size++;
   }
   
   public void addToTail(int item){
      if(head == null && tail == null){
         Node newNode = new Node(null,item,null);
         head = newNode;
         tail = newNode;
      } else {
         Node newNode = new Node(tail,item,null);
         tail = newNode;
      }
      size++;
   }
   
   public void printForward(){
      Node current = head;
      
      while(current != null){
         System.out.print(current.item + " ");
         current = current.next;
      }
   }
   
   public void printBackward(){
      Node current = tail;
      
      while(current != null){
         System.out.print(current.item + " ");
         current = current.prev;
      }
   }
   
   public void menu(){
      System.out.println("""
         
         
         -------MENU-------
         1. Add to Head
         2. Add to Tail
         3. Remove from Head
         4. Remove from Tail
         5. Print first element
         6. Print last element
         7. Print forward
         8. Print backward
         9. Exit
         """);
   }
   public void removeByItem(int item){
         Node current = head;
         
         
         
         // if(head == null && tail == null){
//             System.out.println("Stack is empty!");
//          }
//          else if (head != null || tail != null){
//             while(current != null){
//                System.out.println(1);
//                if (current.item == item){
//                   System.out.println("" + current.next + current.prev);
//                   current = current.next;
//                   current.prev = null;
//                   break;
//                }
//                else {
//                   System.out.println(3);
//                   current = current.next;
//                }
//             }
//             
//          }
//          else {
//             System.out.println("Item not found!");
//          }

            while (current != null) {
            if (current.item == item) {
                // Case 1: If the node to be removed is the head node
                if (current.prev == null) {
                    head = current.next;
                    if (head != null) {
                        head.prev = null;  // If there is a next node, set its prev to null
                    }
                }
                // Case 2: If the node is in the middle or end of the list
                else {
                    if (current.next != null) {
                        current.next.prev = current.prev;
                    }
                    current.prev.next = current.next;
                }
                System.out.println("Node with data " + item + " removed.");
                return;
            }
            current = current.next;
        }
        System.out.println("Node with data " + item + " not found.");
   }
}
