import java.util.*;

public class TestGuardClause{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      int a, b, c;
      a = sc.nextInt();
      b = sc.nextInt();
      c = sc.nextInt();
      
      GuardClauseMethod gc = new GuardClauseMethod(a,b,c);
      gc.display();
   }
}