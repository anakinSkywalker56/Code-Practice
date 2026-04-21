import java.util.Scanner;

public class Practice2{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      int input = 1234;
      String in = Integer.toString(input);
      
      // for(int i=0; i<in.length(); i++){
//          
//       }
      //System.out.print(input%1000/100);
      if (input >= 10 && input < 20) {
         
      }
      if(input > 20) {
         switch(input%100/10){
            case 0:
               break;
            case 1:
               System.out.print("one ");
               break;
            case 2:
               System.out.print("twenty ");
               break;
            case 3:
               System.out.print("thirty ");
               break;
            case 4:
               System.out.print("forty ");
               break;
            case 5:
               System.out.print("fifty ");
               break;
            case 6:
               System.out.print("sixty ");
               break;
            case 7:
               System.out.print("seventy ");
               break;
            case 8:
               System.out.print("eighty ");
               break;
            case 9:
               System.out.print("ninety ");
               break;
            default:
               break;
         }
         
         switch(input%10){
            case 0:
               break;
            case 1:
               System.out.print("one");
               break;
            case 2:
               System.out.print("two");
               break;
            case 3:
               System.out.print("three");
               break;
            case 4:
               System.out.print("four");
               break;
            case 5:
               System.out.print("five");
               break;
            case 6:
               System.out.print("six");
               break;
            case 7:
               System.out.print("seven");
               break;
            case 8:
               System.out.print("eight");
               break;
            case 9:
               System.out.print("nine");
               break;
            default:
               break;
         }
      }
   }
}