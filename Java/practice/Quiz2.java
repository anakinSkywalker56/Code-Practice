import java.util.*;

public class Quiz2{
   public static void main(String[]args){
      Scanner s = new Scanner(System.in);
            
      System.out.print("First Name: ");
      String f = s.nextLine();
      System.out.print("Last Name: ");
      String l = s.nextLine();
      
      Quiz1 q = new Quiz1(f,l);
      q.display();
      Quiz1.anotherDisplay()
   }
}