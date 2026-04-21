import java.util.*;

public class TestSB{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      
      System.out.print("Enter the first String: ");
      String s1 = sc.next();
      System.out.print("Enter the second String: ");
      String s2 = sc.next();
      System.out.print("Find key: ");
      String key = sc.next();
      
      StringBuilders s = new StringBuilders(s1, s2, key);
      s.printSB();
   }
}