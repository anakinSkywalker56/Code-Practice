import java.util.*;

public class arrBack{
   public static void sort(){ 
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter length: ");
      int length = sc.nextInt();
      
      int[] num = new int[length];
      String[] words = new String[length];
      
      for(int i=0; i<length; i++){
         System.out.printf("Enter int array [%d]: ", i);
         num[i] = sc.nextInt();
      }
      
      for(int j=0; j<length; j++){
         System.out.printf("Enter string array [%d]: ", j);
         words[j] = sc.next();
      }
      
      for(int a=0; a<length-1; a++){
         if(num[a] > num[a+1]){
            int temp = num[a];
            num[a] = num[a+1];
            num[a+1] = temp;
         }
      }  
      for(int element1 : num){
         System.out.printf("%d ", element1);
      }
      Arrays.sort(words);
      System.out.println();
      for(String element2 : words){
         System.out.printf("%s ", element2);
      }
   }

}