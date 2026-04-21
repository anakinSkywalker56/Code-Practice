import java.util.*;

public class QueueWithLinkedList{
   private Node front, rear;
   int size = 0;
   
   // Instantiate to empty
   public QueueWithLinkedList(){
      this.front = this.rear = null;
   }
   
   public boolean isEmpty(){
      return front == null;
   }
   
   public void enqueue(int input){
      Node newNode = new Node(input);
      size++;
      if(isEmpty()){
         front = rear = newNode;
         return;
      }
      
      rear.next = newNode;
      rear = newNode;
      
   }
   public int dequeue(){
      if(isEmpty()){
         System.out.println("Queue is empty! Can no longer dequeue");
         rear = null;
         return 0;
      }
      int deq = front.data;
      System.out.print("Dequeued " + deq);
      front = front.next;
      if (size != 0)
         size--;
      return deq;
   }
   public int length(){
      return size;
   }
   public void display(){
      Node current = front;
      System.out.print("Queue: ");
      while(current != null){
         System.out.print(current.data + " ");
         current = current.next;
      }
   }
   public void sort(){
      Node current;
      boolean swapped;
      // if only one inside the queue
      if(front == null || front.next == null){
         display();
         return;
      }
      
      // tbh this is insane why it works
      do{
         current = front;
         swapped = false; // sees if the current evaluation is swapped
         while(current.next != null){
            if(current.data > current.next.data){ // standard bubble sort
               int temp = current.data;
               current.data = current.next.data;
               current.next.data = temp;
               swapped = true;   
            }
            current = current.next;
         }
      }while(swapped);
      
      display();
   }
   public void sum(){
      Node current = front;
      int sum = 0;
      while(current != null){
         sum += current.data;
         current = current.next;
      }
      System.out.println("Sum of the queue: " + sum);
   }
   public void search(int input){
      Node current = front;
      while(current != null){
         if(current.data == input){
            System.out.println(input + " is in the Queue");
            return;
         }
         current = current.next;
      }
      System.out.println(input  + " is NOT in the Queue");
   }
   public void menu(){
      Scanner sc = new Scanner(System.in);
      QueueWithLinkedList q = new QueueWithLinkedList();
      int choice;
      do{
         System.out.print("""
         
         
         ------------MENU------------
         1. Enqueue
         2. Dequeue
         3. Display
         4. Length
         5. Sort
         6. Sum
         7. Search
         8. Exit
         
         
         Enter choice: 
         """);
         choice = sc.nextInt();
         switch(choice){
            case 1:
               System.out.print("Enter number to enqueue: ");
               int input = sc.nextInt();
               q.enqueue(input);
               break;
            case 2:
               q.dequeue();
               break;
            case 3:
               q.display();
               break;
            case 4:
               System.out.print("Length of queue: " + q.length());
               break;
            case 5:
               q.sort();
               break;
            case 6:
               q.sum();
               break;
            case 7: 
               System.out.print("Search: ");
               int search = sc.nextInt();
               q.search(search);
               break;
            default:
               break;
         }
      }while(choice != 8);
   }
}