import java.util.*;

public class TestArray{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      int[] num = new int[10];
      System.out.println(num.length);
      for(int i=0; i<10; i++){
         num[i] = sc.nextInt();
      }
      for(int j=0; j<10; j++){
         System.out.printf("[%d] ", num[j]);      
         
      }
      System.out.println("\nPick an index for the Array: [0][1][2][3][4][5][6][7][8][9][10]");
      System.out.printf("Your Array contains: %d", num[sc.nextInt()]);
   }
}