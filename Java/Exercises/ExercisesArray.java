import java.util.*;

public class ExercisesArray{
   public static void main(String[]args){
      int choice;
      Scanner sc = new Scanner(System.in);
      ArrayFunctions af = new ArrayFunctions();
      
      do{
         System.out.println("\n\n\nWelcome to the program, select an option in the menu");
         System.out.println("[1] Numerical array sort");
         System.out.println("[2] String array sort");
         System.out.println("[3] Sum of array values");
         System.out.println("[4] Grid");
         
        
         choice = sc.nextInt();
      
      
         switch(choice){
            case 1:
               af.NumericSort();
               break;
            case 2:
               break;
            case 3:
               break;
            case 4:
               break;
         }
      }while(choice != 5);
   }
}