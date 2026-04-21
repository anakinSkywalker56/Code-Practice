import java.util.Scanner;

public class BubbleSortLL{
   Node head, tail;
   int size;
   
   public BubbleSortLL(){
      this.head = this.tail = null;
      size = 0;
   }
   public boolean isEmpty(){
      if(head == null) return true;
      return false;
   }
   public void add(int item){
      Node newNode = new Node(item);
      if(isEmpty()){
         head = tail = newNode;
      } else {
         newNode.next = head;
         head = newNode;
      }
   }
   public void remove(int search) {
      if (head == null) return;
   }
   public void display(){
      System.out.print("Linked List: ");
      Node current = head;
      while(current != null){
         System.out.print(" " + current.item);
         current = current.next;
      }
   }
   public void sort(){
      
   
      Node current;
      boolean swapped;
      if(head == null || head.next == null) {display(); return;}
      
      do{
         current = head;
         swapped = false;
         while(current.next != null){
            if(current.item > current.next.item){
               int temp = current.item;
               current.item = current.next.item;
               current.next.item = temp;
               swapped = true;
            }
            current = current.next;
         }
      }while(swapped);
      
      System.out.println("Sorted!");
      display();
   }
   public void menu(){
      Scanner sc = new Scanner(System.in);
      int choice = 0;
      do{
         System.out.print("""
         
         -------------Menu-------------
         [1] Add
         [2] Remove
         [3] Display
         [4] Sort
         [5] Exit
         
         Select option: 
         """);
         
         choice = sc.nextInt();
         
         switch(choice) {
            case 1:
               System.out.print("Enter integer to add: ");
               int add = sc.nextInt();
               add(add);
               break;
            case 2:
               System.out.print("Enter integer to remove: ");
               int remove = sc.nextInt();
               remove(remove);
               break;
            case 3:
               display();
               break;
            case 4:
               sort();
               break;
            case 5:
               break;
         }
      }while(choice != 5);
   }
}