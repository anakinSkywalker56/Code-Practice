import java.util.*;

public class injur{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter the first String: ");
      String s1 = sc.next();
      System.out.print("Enter the second String: ");
      String s2 = sc.next();
      System.out.print("Enter key: ");
      String key = sc.next();
      
      // SB s = new SB(s1, s2, key);
      // s.AppendSb();
   System.out.print(s1.substring(s1.indexOf(key)) + s2);      
        
   }
}