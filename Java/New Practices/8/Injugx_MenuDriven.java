import java.util.Scanner;

public class Injugx_MenuDriven {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        int[] arr = new int[10];
        int size = 10;
        int entersize = 0;

        while (true) {
            System.out.println("""
            1--POPULATE ARRAY ELEMENTS
            2--PRINTING ARRAY ELEMENTS
            3--INSERT NEW ELEMENT
            4--DELETE AN ITEM
            5--SEQUENTIAL SEARCH
            6--FIND MINIMUM
            7--FIND MAXIMUM
            0--EXIT
            """);
            
            
            
            System.out.print("Enter your choice: ");
            int choice = scanner.nextInt();

            if (choice == 0) {
                break;
            }

            switch (choice) {
                case 1:
                    System.out.print("Enter number of elements max of 10: ");
                    entersize = scanner.nextInt();
                    System.out.println("Enter " + entersize + " elements:");
                    for (int i = 0; i < entersize; i++) {
                        arr[i] = scanner.nextInt();
                    }
                    break;

                case 2:
                    System.out.print("Array elements: ");
                    for (int i = 0; i < size; i++) {
                        System.out.print(arr[i] + " ");
                    }
                    System.out.println();
                    break;

                case 3:
                    if (entersize < 10) {
                        System.out.print("Please enter the item to be inserted: ");
                        int insert = scanner.nextInt();
                        System.out.print("Please enter the location to be inserted: ");
                        int location = scanner.nextInt();
                        arr[location-1] = insert;
                        size++;
                    } else {
                        System.out.println("Array is full.");
                    }
                    for (int i = 0; i < arr.length; i++) {
                        System.out.print(arr[i] + " ");
                    }
                    System.out.println();
                    break;

                case 4:
                    if (size > 0) {
                        System.out.print("Enter element to delete: ");
                        int item = scanner.nextInt();
                        int index = -1;
                        for (int i = 0; i < arr.length; i++) {
                            if (arr[i] == item) {
                                index = i;
                                break;
                            }
                        }
                        if (index != -1) {
                            for (int i = index; i < arr.length; i++) {
                                if(i != arr.length-1){
                                arr[i] = arr[i + 1];
                                }
                                else{
                                arr[i] = 0;
                                }
                            }
                            size--;
                            System.out.println("Element is now deleted.");
                        } else {
                            System.out.println("Element is not found.");
                        }
                    } else {
                        System.out.println("Array is currently empty.");
                    }
                    break;

                case 5:
                    System.out.print("Enter element to search: ");
                    int search = scanner.nextInt();
                    boolean found = false;
                    for (int i = 0; i < size; i++) {
                        if (arr[i] == search) {
                            System.out.println("Element found at location " + (i+1));
                            found = true;
                            break;
                        }
                    }
                    if (!found) {
                        System.out.println("Element not found.");
                    }
                    break;

                case 6:
                    if (size > 0) {
                        int min = arr[0];
                        for (int i = 1; i < arr.length; i++) {
                            if (arr[i] < min) {
                                min = arr[i];
                            }
                        }
                        System.out.println("Minimum value among the list: " + min);
                    } else {
                        System.out.println("Array is currently empty.");
                    }
                    break;

                case 7:
                    if (size > 0) {
                        int max = arr[0];
                        for (int i = 1; i < arr.length; i++) {
                            if (arr[i] > max) {
                                max = arr[i];
                            }
                        }
                        System.out.println("Maximum element: " + max);
                    } else {
                        System.out.println("Array is currenly empty.");
                    }
                    break;

                default:
                    System.out.println("Wrong choice bruh");
            }
        }

        scanner.close();
    }
}