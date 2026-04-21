import java.util.*;

public class sort{
   public static void main(String[]args){
      int[] array = {1,1,3,4,3,2,6,5};
      
      sort(array);
      sortNoRepeat(array);
      
      
      System.out.println("Sorted array: ");
        for (int num : array) {
            System.out.print(num + " ");
        }
      //System.out.println("Sorted array with no repeating numbers: " + Arrays.toString(array));
   }
   public static void sort(int[] array){
      int n = array.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = 0; j < n - i - 1; j++) {
                if (array[j] > array[j + 1] && array[j] != array[j + 1]) {
                    // Swapping if the current element is greater than the next one
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
   }
   public static void sortNoRepeat(int[] array){
        int n = array.length;
        boolean swapped;
        do {
            swapped = false;
            for (int i = 0; i < n - 1; i++) {
                if (array[i] > array[i + 1]) {
                    // Swap if the current element is greater than the next one
                    int temp = array[i];
                    array[i] = array[i + 1];
                    array[i + 1] = temp;
                    swapped = true;
                }
            }
            n--;
        } while (swapped);
   }
}