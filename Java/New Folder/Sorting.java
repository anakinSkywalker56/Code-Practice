import java.util.*;

public class Sorting {
   public static void main(String[] args) {
      int[][] scores = {
         {5, 3, 1}, // 1 2 3 = -2 = 0 1 2
         {9, 2, 7}, // 1 2 3 = -2 = 0 1 2
         {4, 8, 6}  // 1 2 3 = -2 = 0 1 2
      };
      
      sort(scores);
      System.out.println(Arrays.deepToString(scores));
   }
   
   
   static void sort(int[][] arr){
      for (int[] array_1D : arr) {
         for (int i = 0; i < array_1D.length - 1; i++) {
            if (array_1D[i] > array_1D[i + 1]) {
               int temp = array_1D[i];         // 5 to temp
               array_1D[i] = array_1D[i + 1];  // 3 to first
               array_1D[i + 1] = temp;         // temp 5 to [1]
            }
         }
      }
   }
   
   static void sort2D(int[][] scores){
      for(int i=0; i<scores.length; i++){ // each 1d array?
         for(int j=0; j<scores[i].length; j++){ // each element in 1d array?
            for(int k=0; k<scores[i].length-1; k++){ // each column
               if(scores[i][k] > scores[i][k+1]){
                  int temp = scores[i][k];
                  scores[i][k] = scores[i][k+1];
                  scores[i][k+1] = temp;
               }
            }
         }
      }
   }
}  