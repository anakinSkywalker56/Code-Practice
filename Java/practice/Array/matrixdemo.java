import java.util.*;

public class matrixdemo{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      matrix m = new matrix(0);
      
      int[][] m1 = m.scan();
      int[][] m2 = m.scan();
      
      int[][] ans = m.calc(m1, m2);
      System.out.println("\n\nAnswer: ");
      m.display(ans);
      System.out.println("\n\nEven numbers: ");
      m.even(ans);
      System.out.println("\n\nCenter numbers: ");
      m.center(ans);
      System.out.println("\n\nIntersection of the two matrix: ");
      m.intersection(m1,m2);
      System.out.println("\n\nUnion of the two matrix: ");
      m.union(m1,m2);
   }
}