import  java.util.*;

public class main {
   public static void main(String[] args) {
      Scanner scan = new Scanner (System.in);
      StackClass stack = new StackClass();
      
      int choice, item;
      do {
         System.out.printf("""
         
         **********MENU**********
         1) isEmpty 
         2) Push    
         3) Pop     
         4) Top
         5) Print
         6) -EXIT-
         
         Choose option: 
         """);
         
         choice = scan.nextInt();
         
         switch(choice){
            case 1:
               if (stack.isEmpty()) {
                  System.out.println("Stack is empty");
               }
               else {
                  System.out.println("Stack is NOT empty");
               }
               break;
            case 2:
               System.out.print("Enter item to push: ");
               item = scan.nextInt();
               stack.push(item);
               break;
            case 3:
               stack.pop();
               break;
            case 4:
               System.out.println("Top: " + stack.top());
               break;
            case 5:
               System.out.println("--p r i n t i n g--");
               stack.print();
               break;
            case 6:
               System.out.println("-----EXIT-----");
               System.exit(0);
               break;
            default:
               System.out.println("INVALID INPUT! CHOOSE FROM 1 -6 ONLY. THANK YOU");
               break;
         }
      } while(choice != 6);
   }
}