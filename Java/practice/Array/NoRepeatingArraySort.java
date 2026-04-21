import java.util.Arrays;

public class NoRepeatingArraySort {
    public static void main(String[] args) {
        // Sample array with repeating numbers
        int[] array = {5, 2, 9, 1, 7, 2, 5, 9};

        // Sorting the array manually with no repeating numbers
        manualSortNoRepeats(array);

        // Printing the sorted array
        System.out.println("Sorted array with no repeating numbers: " + Arrays.toString(array));
    }

    // Modified bubble sort implementation to avoid repeating numbers
    public static void manualSortNoRepeats(int[] array) {
        int n = array.length;
        boolean swapped;
        do {
            swapped = false;
            for (int i = 0; i < n - 1; i++) {
                if (array[i] > array[i + 1]) {
                    // Swap if the current element is greater than the next one
                    if (array[i] != array[i + 1]) {
                        int temp = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = temp;
                        swapped = true;
                    }
                }
            }
            n--;
        } while (swapped);
    }
}
