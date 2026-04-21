/*
GROUP 6 Leader: Injug, Anakin

Baclohan
Cortes
Bagonggong
Tamayo
Atamosa
Necessario

Main Method with menu implementation
*/

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        BST tree = new BST();
        Scanner scanner = new Scanner(System.in);
        int choice = 0;

        while (choice != 8) {
            System.out.println("\n1. Insert");
            System.out.println("2. Search");
            System.out.println("3. Delete");
            System.out.println("4. Inorder Traversal");
            System.out.println("5. Postorder Traversal");
            System.out.println("6. Level-order Traversal");
            System.out.println("7. Display Tree");
            System.out.println("8. Exit");
            System.out.print("Enter choice: ");
            choice = scanner.nextInt();

            if (choice == 1) {
                System.out.print("Enter value to insert: ");
                int val = scanner.nextInt();
                tree.insert(val);
            } else if (choice == 2) {
                System.out.print("Enter value to search: ");
                int val = scanner.nextInt();
                boolean found = tree.search(val);
                System.out.println(found ? "Value found in the tree." : "Value not found.");
            } else if (choice == 3) {
                System.out.print("Enter value to delete: ");
                int val = scanner.nextInt();
                tree.delete(val);
            } else if (choice == 4) {
                System.out.print("Inorder Traversal: ");
                tree.inorder();
            } else if (choice == 5) {
                System.out.print("Postorder Traversal: ");
                tree.postorder();
            } else if (choice == 6) {
                System.out.print("Level-order Traversal: ");
                tree.levelOrder();
            } else if (choice == 7) {
                tree.displayTree(); 
            } else if (choice == 8) {
                System.out.println("Program ended.");
            } else {
                System.out.println("Invalid choice.");
            }
        }

        scanner.close();
    }
}
