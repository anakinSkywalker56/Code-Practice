import java.util.Scanner;

public class StackMain{
   public static void main(String[]args){
      StackCalc stack  = new StackCalc();
      Scanner sc = new Scanner(System.in);
      char choice;
      
      
      
      do{
         stack.menu();
         choice = sc.next().charAt(0);
         switch (choice) {
            case '+':
               stack.add();
               break;
            case '-':
               stack.subtract();
               break;
            case '/':
               stack.divide();
               break;
            case '*':
               stack.multiply();
               break;
            case '%':
               stack.modulo();
               break;
            case 'e':
               System.out.println("Terminating...");
               break;
            default:
               System.out.println("Invalid input!");
               break;
            
         }
      }while(choice != 'e');
   }
}