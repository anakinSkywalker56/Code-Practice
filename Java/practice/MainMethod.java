import java.util.*;

public class MainMethod{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
         
      System.out.print("Enter num 1: ");
      int num = sc.nextInt();
      
      Backbone b = new Backbone(num);
      b.display();
   }
}