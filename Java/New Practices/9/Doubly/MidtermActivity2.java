//Midterm 2

import java.util.Scanner;

public class MidtermActivity2{
   public static void main(String[]args){
      DoublyLinkedList ok = new DoublyLinkedList();
      Scanner sc = new Scanner(System.in);
      int choice;
      
      
      do{
         ok.menu();
         choice = sc.nextInt();
         
         switch(choice){
            case 1:
               System.out.print("Enter number to add to head: ");
               ok.addToHead(sc.nextInt());
               break;
            case 2:
               System.out.print("Enter number to add to tail: ");
               ok.addToTail(sc.nextInt());
               break;
            case 3:
               ok.removeHead();
               break;
            case 5:
               if(ok.head != null)
                  System.out.print("First Element: " + ok.head.item);
               else
                  System.out.print("List is empty");
            case 6: 
               if(ok.tail != null)
                  System.out.print("Last Element: " + ok.tail.item);
               else
                  System.out.print("List is empty");
            case 7:
               System.out.print("Printing Forward: ");
               ok.printForward();
               
               break;
            case 8:
               System.out.print("\nPrinting Backward: ");
               ok.printBackward();
               break;
            case 9:
               System.out.print("Terminating...");
               break;
            case 10: 
               System.out.print("Enter item to remove: ");
               int item = sc.nextInt();
               ok.removeByItem(item);
         }
      }while(choice != 9);
   }
}