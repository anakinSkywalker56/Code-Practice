import java.util.*;


// Class name / Filename
public class Asher{
// Access modifier
   // Main method
   public static void main(String[]args){ // Run
      int number = 4;
      char letter = 'a';
      String word = "Asher";
      boolean isTrue = true;
      
      // Object
      Scanner sc = new Scanner(System.in);
      
      
      /*
      for
      while
      foreach
      do while
      */
      
      
      int choice;
      do{
         System.out.print("""
         
         --------------Menu--------------
         [1] Ask for a number then print
         [2] print char
         [3] print string
         [4] print boolean
         [-] enter any key to exit
         
         Enter your choice: """);
         choice = sc.nextInt();
         
         switch(choice){
            case 1:
               System.out.println("Enter number: ");
               number = sc.nextInt();
               System.out.printf("%d is the number i entered", number);
               break;
            case 2:
               System.out.println(letter);
               break;
            case 3:
               System.out.println(word);
               break;
            case 4:
               System.out.println(isTrue);
               break;
            default:
               break;
         }
      }while(choice != 5);
      
      
      // Logical operators
      // < > == != <= >= 
      for(int i = 0; i < 5; i++){
         System.out.print("*");
      }
      
      
   }
   public void printNumber(){
      return;
   }
}