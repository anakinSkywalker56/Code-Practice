import java.util.*;

public class MinMax{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      int n = sc.nextInt();
      int[] numArr = new int[n];
      for(int i=0; i<n;i++){
         numArr[i] = sc.nextInt();
      }
      Arrays.sort(numArr);
      System.out.println("min: "+numArr[0]);
      System.out.println("max: "+numArr[n-1]);
   }
}